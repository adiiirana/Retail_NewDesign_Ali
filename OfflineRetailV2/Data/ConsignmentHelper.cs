using System;
using System.Data;
using System.Data.SqlClient;

namespace OfflineRetailV2.Data
{
    /// <summary>
    /// Consignment till helpers. Active when Settings.IsConsignmentActive == 1.
    /// CommissionPercent is the store-kept share of net sale; consignor payable is the remainder.
    /// </summary>
    public static class ConsignmentHelper
    {
        public static bool IsActive
        {
            get { return Settings.IsConsignmentActive == 1; }
        }

        public static void EnsureColumns(DataTable table)
        {
            if (table == null) return;
            if (!table.Columns.Contains("CONSIGNORID"))
                table.Columns.Add("CONSIGNORID", typeof(string));
            if (!table.Columns.Contains("CONSIGNORNAME"))
                table.Columns.Add("CONSIGNORNAME", typeof(string));
            if (!table.Columns.Contains("CONSIGNORCOMMISSIONRATE"))
                table.Columns.Add("CONSIGNORCOMMISSIONRATE", typeof(string));
            if (!table.Columns.Contains("CONSIGNORCOMMISSIONAMOUNT"))
                table.Columns.Add("CONSIGNORCOMMISSIONAMOUNT", typeof(string));
            if (!table.Columns.Contains("CONSIGNORAMOUNT"))
                table.Columns.Add("CONSIGNORAMOUNT", typeof(string));
        }

        public static void CalculateAmounts(double netLine, double storeCommissionPercent,
            out double storeCommissionAmount, out double consignorAmount)
        {
            // Returns carry a negative net line: compute on the absolute value and keep the sign
            // so the consignor share is clawed back (negative) instead of being clamped to zero.
            double sign = netLine < 0 ? -1.0 : 1.0;
            netLine = Math.Abs(netLine);
            if (storeCommissionPercent < 0) storeCommissionPercent = 0;
            if (storeCommissionPercent > 100) storeCommissionPercent = 100;

            storeCommissionAmount = Math.Round(netLine * storeCommissionPercent / 100.0, 3);
            consignorAmount = Math.Round(netLine - storeCommissionAmount, 3);
            storeCommissionAmount = sign * storeCommissionAmount;
            consignorAmount = sign * consignorAmount;
        }

        /// <summary>
        /// Pro-rata consignor share for a returned quantity of an original consigned Item line.
        /// Amounts are returned negative (clawback). Returns false when the original line is not consigned.
        /// Runs on the supplied open connection/transaction so it is safe during the POS save.
        /// </summary>
        public static bool GetReturnShare(SqlConnection conn, SqlTransaction tran, int originalItemId, double returnQtyAbs,
            out int consignorId, out double rate, out double storeCommissionAmount, out double consignorAmount)
        {
            consignorId = 0;
            rate = 0;
            storeCommissionAmount = 0;
            consignorAmount = 0;
            if (!IsActive || conn == null || originalItemId <= 0 || returnQtyAbs <= 0) return false;

            SqlCommand cmd = null;
            SqlDataReader rdr = null;
            try
            {
                cmd = new SqlCommand(" select ISNULL(ConsignorID,0) as CID, ISNULL(ConsignorCommissionRate,0) as Rate, "
                                   + " ISNULL(ConsignorCommissionAmount,0) as CommAmt, ISNULL(ConsignorAmount,0) as Amt, ISNULL(Qty,0) as Qty "
                                   + " from Item where ID = @ID ", conn, tran);
                cmd.Parameters.Add(new SqlParameter("@ID", SqlDbType.Int)).Value = originalItemId;
                rdr = cmd.ExecuteReader();
                double origQty = 0, origComm = 0, origAmt = 0;
                if (rdr.Read())
                {
                    consignorId = GeneralFunctions.fnInt32(rdr["CID"].ToString());
                    rate = GeneralFunctions.fnDouble(rdr["Rate"].ToString());
                    origComm = GeneralFunctions.fnDouble(rdr["CommAmt"].ToString());
                    origAmt = GeneralFunctions.fnDouble(rdr["Amt"].ToString());
                    origQty = GeneralFunctions.fnDouble(rdr["Qty"].ToString());
                }
                rdr.Close();
                rdr.Dispose();
                rdr = null;
                cmd.Dispose();
                cmd = null;

                if (consignorId <= 0 || Math.Abs(origQty) < 0.0000001) { consignorId = 0; rate = 0; return false; }

                double ratio = returnQtyAbs / Math.Abs(origQty);
                if (ratio > 1) ratio = 1;
                storeCommissionAmount = -Math.Round(Math.Abs(origComm) * ratio, 3);
                consignorAmount = -Math.Round(Math.Abs(origAmt) * ratio, 3);
                return true;
            }
            catch
            {
                try { if (rdr != null && !rdr.IsClosed) rdr.Close(); } catch { }
                try { if (cmd != null) cmd.Dispose(); } catch { }
                consignorId = 0;
                rate = 0;
                storeCommissionAmount = 0;
                consignorAmount = 0;
                return false;
            }
        }

        public static double GetLineNet(DataRow row)
        {
            if (row == null) return 0;
            // POS basket PRICE is the line total (rate * qty, already net of line discount);
            // it is negative for return lines.
            double price = 0;

            if (row.Table.Columns.Contains("PRICE") && row["PRICE"] != null && row["PRICE"] != DBNull.Value)
                price = GeneralFunctions.fnDouble(row["PRICE"].ToString());
            else if (row.Table.Columns.Contains("Price") && row["Price"] != null && row["Price"] != DBNull.Value)
                price = GeneralFunctions.fnDouble(row["Price"].ToString());

            return price;
        }

        public static void ApplyCommissionAmount(DataRow row)
        {
            if (row == null) return;
            EnsureColumns(row.Table);

            double rate = GeneralFunctions.fnDouble(row["CONSIGNORCOMMISSIONRATE"] == null ? "0" : row["CONSIGNORCOMMISSIONRATE"].ToString());
            double net = GetLineNet(row);
            double storeAmt;
            double consignorAmt;
            CalculateAmounts(net, rate, out storeAmt, out consignorAmt);
            row["CONSIGNORCOMMISSIONAMOUNT"] = storeAmt.ToString();
            row["CONSIGNORAMOUNT"] = consignorAmt.ToString();
        }

        /// <summary>
        /// Fill consignor + commission on basket rows from product assignment when empty.
        /// Never throws — POS totals must stay stable if DB/lookup fails.
        /// </summary>
        public static void EnrichBasket(DataTable basket)
        {
            if (!IsActive || basket == null) return;
            if (SystemVariables.Conn == null) return;

            try
            {
                EnsureColumns(basket);

                PosDataObject.Consignor obj = new PosDataObject.Consignor();
                obj.Connection = SystemVariables.Conn;

                foreach (DataRow row in basket.Rows)
                {
                    if (row.RowState == DataRowState.Deleted || row.RowState == DataRowState.Detached) continue;

                    string existing = row["CONSIGNORID"] == null || row["CONSIGNORID"] == DBNull.Value
                        ? "" : row["CONSIGNORID"].ToString();
                    if (existing == "0") continue; // already resolved as non-consigned
                    if (!string.IsNullOrEmpty(existing))
                    {
                        ApplyCommissionAmount(row);
                        continue;
                    }

                    int productId = 0;
                    if (row.Table.Columns.Contains("ID"))
                        productId = GeneralFunctions.fnInt32(row["ID"].ToString());
                    else if (row.Table.Columns.Contains("PRODUCTID"))
                        productId = GeneralFunctions.fnInt32(row["PRODUCTID"].ToString());
                    if (productId <= 0) continue;

                    string productType = row.Table.Columns.Contains("PRODUCTTYPE") ? row["PRODUCTTYPE"].ToString() : "";
                    if (productType == "G" || productType == "A" || productType == "B" || productType == "C"
                        || productType == "X" || productType == "O" || productType == "Z" || productType == "H"
                        || productType == "Q" || productType == "N")
                    {
                        ClearRow(row);
                        continue;
                    }

                    int consignorId;
                    string consignorName;
                    double commissionPercent;
                    if (!obj.GetConsignorForProduct(productId, out consignorId, out consignorName, out commissionPercent))
                    {
                        ClearRow(row);
                        continue;
                    }

                    row["CONSIGNORID"] = consignorId.ToString();
                    row["CONSIGNORNAME"] = consignorName ?? "";
                    row["CONSIGNORCOMMISSIONRATE"] = commissionPercent.ToString();
                    ApplyCommissionAmount(row);
                }
            }
            catch
            {
                // Totals / receipt must not crash if consignor enrich fails
            }
        }

        public static void ClearRow(DataRow row)
        {
            if (row == null) return;
            EnsureColumns(row.Table);
            row["CONSIGNORID"] = "0";
            row["CONSIGNORNAME"] = "";
            row["CONSIGNORCOMMISSIONRATE"] = "0";
            row["CONSIGNORCOMMISSIONAMOUNT"] = "0";
            row["CONSIGNORAMOUNT"] = "0";
        }

        /// <summary>
        /// Resolve consignment snapshot for a product line at persist time.
        /// Uses a dedicated connection so it is safe during an open POS save transaction.
        /// </summary>
        public static void ResolveForProduct(SqlConnection conn, int productId, double netLine,
            out int consignorId, out double rate, out double storeCommissionAmount, out double consignorAmount)
        {
            ResolveForProduct(conn, null, productId, netLine, out consignorId, out rate, out storeCommissionAmount, out consignorAmount);
        }

        /// <summary>
        /// Same as above; when a transaction is supplied the lookup is enlisted in it
        /// (avoids blocking on rows locked by the open POS save transaction).
        /// </summary>
        public static void ResolveForProduct(SqlConnection conn, SqlTransaction tran, int productId, double netLine,
            out int consignorId, out double rate, out double storeCommissionAmount, out double consignorAmount)
        {
            if (tran != null && conn != null && IsActive && productId > 0)
            {
                consignorId = 0;
                rate = 0;
                storeCommissionAmount = 0;
                consignorAmount = 0;
                string txName;
                if (!PosDataObject.Consignor.GetConsignorForProductOnCommand(conn, tran, productId, out consignorId, out txName, out rate))
                {
                    consignorId = 0;
                    rate = 0;
                    return;
                }
                CalculateAmounts(netLine, rate, out storeCommissionAmount, out consignorAmount);
                return;
            }

            consignorId = 0;
            rate = 0;
            storeCommissionAmount = 0;
            consignorAmount = 0;

            if (!IsActive || productId <= 0) return;

            string cs = null;
            if (conn != null && !string.IsNullOrEmpty(conn.ConnectionString))
                cs = conn.ConnectionString;
            else if (!string.IsNullOrEmpty(SystemVariables.ConnectionString))
                cs = SystemVariables.ConnectionString;
            if (string.IsNullOrEmpty(cs)) return;

            using (SqlConnection lookupConn = new SqlConnection(cs))
            {
                PosDataObject.Consignor obj = new PosDataObject.Consignor();
                obj.Connection = lookupConn;
                string name;
                if (!obj.GetConsignorForProduct(productId, out consignorId, out name, out rate))
                {
                    consignorId = 0;
                    rate = 0;
                    return;
                }
            }

            CalculateAmounts(netLine, rate, out storeCommissionAmount, out consignorAmount);
        }
    }
}
