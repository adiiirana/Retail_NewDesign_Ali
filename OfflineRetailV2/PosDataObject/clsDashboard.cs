using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace PosDataObject
{
    /// <summary>
    /// Figures for the admin dashboards (Overview, Sales, Operations). Read only: every query is a SELECT.
    /// The sales rules are the ones the existing dashboard report uses (Sales.AlignDashboardSalesAmounts):
    /// completed invoices (Status 3; a void changes it to 4), "Sales" lines, no tagged lines, and no
    /// account payments / gift certificates / credits (ProductType A,G,C,X,Z,H).
    /// </summary>
    public class Dashboard
    {
        private const string LineFilter =
            " t.TransDate >= @F and t.TransDate < @T and inv.Status = 3 and i.ServiceType = 'Sales' "
            + " and isnull(i.Tagged,'') <> 'X' and i.ProductType not in ('A','G','C','X','Z','H') ";

        private const string LineFrom =
            " from item i inner join invoice inv on i.InvoiceNo = inv.ID inner join trans t on t.ID = inv.TransactionNo ";

        private readonly string _connectionString;
        private readonly bool _taxInclusive;

        public Dashboard(string connectionString, bool taxInclusive)
        {
            _connectionString = connectionString;
            _taxInclusive = taxInclusive;
        }

        // tax inclusive: what the customer was charged for the line; otherwise the line before tax
        private string LineAmount
        {
            get
            {
                return _taxInclusive
                    ? "round(isnull(i.TaxIncludePrice,0),2)"
                    : "round(isnull(i.Price,0)*isnull(i.Qty,0)-isnull(i.Discount,0),2)";
            }
        }

        /// <param name="from">first day, included</param>
        /// <param name="to">last day, included</param>
        public SalesFigures FetchSales(DateTime from, DateTime to)
        {
            DateTime start = from.Date, end = to.Date.AddDays(1);
            DateTime prevStart = start - (end - start);

            string invoices = " select t.TransDate, isnull(inv.Coupon,0) as Coupon, sum(" + LineAmount + ") as Amount, "
                + " sum(isnull(i.Discount,0)) as Discount, "
                + " sum(round(isnull(i.TaxTotal1,0)*(100-isnull(inv.CouponPerc,0))/100,2) "
                + "   + round(isnull(i.TaxTotal2,0)*(100-isnull(inv.CouponPerc,0))/100,2) "
                + "   + round(isnull(i.TaxTotal3,0)*(100-isnull(inv.CouponPerc,0))/100,2)) as Tax "
                + LineFrom + " where " + LineFilter
                + " group by inv.ID, t.TransDate, inv.Coupon ";

            // a refund line has a negative amount but a positive quantity
            string signedQty = "sum(case when " + LineAmount + " < 0 then -abs(isnull(i.Qty,0)) else isnull(i.Qty,0) end)";
            string products = " select top 10 max(i.Description) as Name, " + signedQty + " as Qty, sum(" + LineAmount + ") as Amount "
                + LineFrom + " where " + LineFilter
                + " group by case when isnull(i.ProductID,0) > 0 then cast(i.ProductID as nvarchar(200)) else i.Description end "
                + " having sum(" + LineAmount + ") > 0 order by Amount desc, Name ";
            string categories = " select case when isnull(max(c.Description),'') = '' then 'Other' else max(c.Description) end as Name, "
                + signedQty + " as Qty, sum(" + LineAmount + ") as Amount "
                + LineFrom + " left join category c on c.ID = i.CategoryID where " + LineFilter
                + " group by c.ID having sum(" + LineAmount + ") > 0 order by Amount desc, Name ";

            SalesFigures f = new SalesFigures { From = start, To = to.Date };
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                List<InvoiceRow> rows = new List<InvoiceRow>();
                using (SqlCommand cmd = Command(conn, invoices, prevStart, end))
                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read())
                        rows.Add(new InvoiceRow
                        {
                            Date = Convert.ToDateTime(r["TransDate"]),
                            Coupon = Convert.ToDecimal(r["Coupon"]),
                            Amount = Convert.ToDecimal(r["Amount"]),
                            Discount = Convert.ToDecimal(r["Discount"]),
                            Tax = Convert.ToDecimal(r["Tax"])
                        });
                Summarise(f, rows, start, _taxInclusive);
                f.Products = NamedRows(conn, products, start, end);
                f.Categories = NamedRows(conn, categories, start, end);
            }
            return f;
        }

        /// <summary>Totals for the period and the one before it, plus the hours of the period.</summary>
        public static void Summarise(SalesFigures f, IEnumerable<InvoiceRow> rows, DateTime start, bool taxInclusive)
        {
            f.Current = new SalesTotals();
            f.Previous = new SalesTotals();
            f.Hours = Enumerable.Range(0, 24).Select(h => new HourFigure { Hour = h }).ToArray();
            foreach (InvoiceRow row in rows)
            {
                // Coupon is the discount given on the whole invoice; the lines do not include it
                decimal coupon = Math.Round(row.Coupon, 2, MidpointRounding.AwayFromZero);
                decimal charged = row.Amount - coupon;
                decimal gross = taxInclusive ? charged : charged + row.Tax;
                bool current = row.Date >= start;
                SalesTotals t = current ? f.Current : f.Previous;
                t.Gross += gross;
                t.Net += gross - row.Tax;
                t.Tax += row.Tax;
                t.Discounts += row.Discount + coupon;
                t.Orders++;
                if (!current) continue;
                HourFigure hour = f.Hours[row.Date.Hour];
                hour.Amount += gross;
                hour.Orders++;
            }
        }

        public OperationsFigures FetchOperations(DateTime from, DateTime to)
        {
            DateTime start = from.Date, end = to.Date.AddDays(1);
            OperationsFigures f = new OperationsFigures { From = start, To = to.Date, Attendance = new List<AttendanceRow>() };
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string voided = " select count(*) as Sales, isnull(sum(isnull(inv.TotalSale,0)),0) as Value, isnull(sum(n.Items),0) as Items "
                    + " from invoice inv cross apply (select count(*) as Items from item i where i.InvoiceNo = inv.ID "
                    + "   and isnull(i.Tagged,'') <> 'X' and i.ProductType not in ('C','Z','H')) n "
                    + " where inv.ID in (select v.InvoiceNo from VoidInv v where v.VoidOn >= @F and v.VoidOn < @T) ";
                using (SqlCommand cmd = Command(conn, voided, start, end))
                using (SqlDataReader r = cmd.ExecuteReader())
                    if (r.Read())
                    {
                        f.VoidedSales = Convert.ToInt32(r["Sales"]);
                        f.VoidedItems = Convert.ToInt32(r["Items"]);
                        f.VoidedValue = Convert.ToDecimal(r["Value"]);
                    }

                // same test as the Unpaid Invoices screen (total above what was tendered), for completed sales of the period
                string unpaid = " select count(*) as Cnt, isnull(sum(x.Due),0) as Due from ( "
                    + " select isnull(inv.TotalSale,0) - isnull((select sum(td.TenderAmount) from Tender td where td.TransactionNo = inv.TransactionNo),0) as Due "
                    + " from invoice inv inner join trans t on t.ID = inv.TransactionNo "
                    + " where t.TransDate >= @F and t.TransDate < @T and inv.Status = 3 ) x where x.Due > 0 ";
                using (SqlCommand cmd = Command(conn, unpaid, start, end))
                using (SqlDataReader r = cmd.ExecuteReader())
                    if (r.Read())
                    {
                        f.UnpaidInvoices = Convert.ToInt32(r["Cnt"]);
                        f.UnpaidAmount = Convert.ToDecimal(r["Due"]);
                    }

                string attendance = " select a.EmpID, a.DayStart, a.DayEnd, a.ShiftStartDate, isnull(e.FirstName,'') as FirstName, isnull(e.LastName,'') as LastName "
                    + " from AttendanceInfo a left join Employee e on e.ID = a.EmpID "
                    + " where a.DayStart >= @F and a.DayStart < @T order by a.DayStart desc ";
                using (SqlCommand cmd = Command(conn, attendance, start, end))
                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read())
                        f.Attendance.Add(new AttendanceRow
                        {
                            EmployeeId = Convert.ToInt32(r["EmpID"]),
                            Name = (r["FirstName"] + " " + r["LastName"]).Trim(),
                            Date = Convert.ToDateTime(r["DayStart"]).Date,
                            ClockIn = Convert.ToDateTime(r["DayStart"]),
                            ClockOut = r["DayEnd"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["DayEnd"]),
                            ShiftStart = r["ShiftStartDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["ShiftStartDate"])
                        });

                List<ShiftEmployee> staff = new List<ShiftEmployee>();
                string emp = " select ID, isnull(FirstName,'') as FirstName, isnull(LastName,'') as LastName, CreatedOn from Employee "
                    + " where isnull(EmpShift,0) > 0 and isnull(DeleteFlag,'N') <> 'Y' and isnull(Locked,'N') <> 'Y' ";
                using (SqlCommand cmd = Command(conn, emp, start, end))
                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read())
                        staff.Add(new ShiftEmployee
                        {
                            Id = Convert.ToInt32(r["ID"]),
                            Name = (r["FirstName"] + " " + r["LastName"]).Trim(),
                            Since = r["CreatedOn"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(r["CreatedOn"]).Date
                        });

                HashSet<DateTime> holidays = new HashSet<DateTime>();
                using (SqlCommand cmd = Command(conn, " select HolidayDate from HolidayMaster where HolidayDate >= @F and HolidayDate < @T ", start, end))
                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read()) if (r[0] != DBNull.Value) holidays.Add(Convert.ToDateTime(r[0]).Date);

                AddAbsences(f, staff, holidays, DateTime.Today);
            }
            return f;
        }

        /// <summary>
        /// Absent = has a shift but did not clock in on a past day when somebody else did (so closed days, and
        /// shops that do not use the time clock, report nobody). Holidays are left out.
        /// Late = clocked in after the shift started, as in the existing Late report.
        /// </summary>
        public static void AddAbsences(OperationsFigures f, IEnumerable<ShiftEmployee> staff, ICollection<DateTime> holidays, DateTime today)
        {
            List<ShiftEmployee> team = staff.ToList();
            List<AttendanceRow> absent = new List<AttendanceRow>();
            foreach (IGrouping<DateTime, AttendanceRow> day in f.Attendance.GroupBy(a => a.Date))
            {
                if (day.Key >= today || holidays.Contains(day.Key)) continue;
                HashSet<int> present = new HashSet<int>(day.Select(a => a.EmployeeId));
                foreach (ShiftEmployee e in team)
                    if (e.Since <= day.Key && !present.Contains(e.Id))
                        absent.Add(new AttendanceRow { EmployeeId = e.Id, Name = e.Name, Date = day.Key });
            }
            f.Late = f.Attendance.Count(a => a.IsLate);
            f.Absent = absent.Count;
            f.Attendance = f.Attendance.Concat(absent).OrderByDescending(a => a.Date)
                .ThenByDescending(a => a.ClockIn ?? DateTime.MinValue).ThenBy(a => a.Name).ToList();
        }

        private static SqlCommand Command(SqlConnection conn, string sql, DateTime from, DateTime to)
        {
            SqlCommand cmd = new SqlCommand(sql, conn) { CommandTimeout = 120 };
            cmd.Parameters.Add(new SqlParameter("@F", SqlDbType.DateTime)).Value = from;
            cmd.Parameters.Add(new SqlParameter("@T", SqlDbType.DateTime)).Value = to;
            return cmd;
        }

        private static List<NamedFigure> NamedRows(SqlConnection conn, string sql, DateTime from, DateTime to)
        {
            List<NamedFigure> list = new List<NamedFigure>();
            using (SqlCommand cmd = Command(conn, sql, from, to))
            using (SqlDataReader r = cmd.ExecuteReader())
                while (r.Read())
                    list.Add(new NamedFigure { Name = r["Name"].ToString(), Qty = Convert.ToDecimal(r["Qty"]), Amount = Convert.ToDecimal(r["Amount"]) });
            return list;
        }

        // ---------------- results ----------------
        public class InvoiceRow { public DateTime Date; public decimal Coupon, Amount, Discount, Tax; }

        public class SalesTotals
        {
            /// <summary>What customers paid, tax included.</summary>
            public decimal Gross;
            /// <summary>Gross without tax.</summary>
            public decimal Net;
            public decimal Tax, Discounts;
            public int Orders;
            public decimal Average { get { return Orders == 0 ? 0 : Gross / Orders; } }
        }

        public class HourFigure { public int Hour; public decimal Amount; public int Orders; }

        public class NamedFigure { public string Name; public decimal Qty, Amount; }

        public class SalesFigures
        {
            public DateTime From, To;
            public SalesTotals Current = new SalesTotals(), Previous = new SalesTotals();
            public HourFigure[] Hours = new HourFigure[0];
            public List<NamedFigure> Products = new List<NamedFigure>(), Categories = new List<NamedFigure>();
        }

        public class ShiftEmployee { public int Id; public string Name; public DateTime Since; }

        public class AttendanceRow
        {
            public int EmployeeId;
            public string Name;
            public DateTime Date;
            public DateTime? ClockIn, ClockOut, ShiftStart;
            public bool IsLate { get { return ClockIn.HasValue && ShiftStart.HasValue && ClockIn > ShiftStart; } }
        }

        public class OperationsFigures
        {
            public DateTime From, To;
            public int VoidedItems, VoidedSales, UnpaidInvoices, Late, Absent;
            public decimal VoidedValue, UnpaidAmount;
            public List<AttendanceRow> Attendance = new List<AttendanceRow>();
        }
    }
}
