using OfflineRetailV2.Data;
using System;
using System.Data;
using System.Data.SqlClient;

namespace OfflineRetailV2.SumUp
{
    /// <summary>
    /// Local log of SumUp card payments, shown in General Settings > SumUp Transactions.
    /// A row is written before the card is charged. InvoiceNo stays 0 until the sale is saved.
    /// </summary>
    public static class SumUpPaymentStore
    {
        public const string Pending = "PENDING";            // no final answer from SumUp yet
        public const string Paid = "PAID";                  // paid; InvoiceNo 0 = the sale is not saved yet
        public const string PaidNoSale = "PAID - NO SALE";  // paid, but the cashier gave up the sale: refund it in SumUp
        public const string Failed = "FAILED";
        public const string Unconfirmed = "UNCONFIRMED";    // SumUp gave no answer; the cashier confirmed nothing was taken

        /// <summary>Returns the new row id, or 0 when it could not be saved.</summary>
        public static int Insert(int invoiceNo, string reference, string checkoutId, decimal amount,
            string currency, string status, string errorMessage, string payUrl = "",
            string method = "CHECKOUT", string clientTransactionId = "")
        {
            try
            {
                using (SqlConnection con = new SqlConnection(SystemVariables.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(
                    " insert into SumUpPayment(UserID, InvoiceNo, CheckoutReference, CheckoutId, Amount, Currency, Status, ErrorMessage, PayUrl, Method, ClientTransactionId) "
                    + " values (@UserID, @InvoiceNo, @Ref, @CheckoutId, @Amount, @Currency, @Status, @Err, @PayUrl, @Method, @ClientTxnId); select cast(SCOPE_IDENTITY() as int) ", con))
                {
                    cmd.Parameters.AddWithValue("@UserID", SystemVariables.CurrentUserID);
                    cmd.Parameters.AddWithValue("@InvoiceNo", invoiceNo);
                    cmd.Parameters.AddWithValue("@Ref", reference ?? "");
                    cmd.Parameters.AddWithValue("@CheckoutId", checkoutId ?? "");
                    cmd.Parameters.AddWithValue("@Amount", amount);
                    cmd.Parameters.AddWithValue("@Currency", currency ?? "");
                    cmd.Parameters.AddWithValue("@Status", status ?? "");
                    cmd.Parameters.AddWithValue("@Err", Trim(errorMessage, 400));
                    cmd.Parameters.AddWithValue("@PayUrl", Trim(payUrl, 400));
                    cmd.Parameters.AddWithValue("@Method", method ?? "CHECKOUT");
                    cmd.Parameters.AddWithValue("@ClientTxnId", clientTransactionId ?? "");
                    con.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (Exception) { return 0; }
        }

        // All cashiers and tills: a payment without a sale must be visible to whoever opens the list.
        public static DataTable Fetch()
        {
            return Query(" select top 1000 " + Columns + " from SumUpPayment order by ID desc ");
        }

        /// <summary>This till's payments that are not settled: no final answer yet, or paid without a saved sale. Throws on a database error.</summary>
        public static DataTable FetchOpen(string referencePrefix)
        {
            return Query(" select " + Columns + " from SumUpPayment where InvoiceNo=0 and Status in ('" + Pending + "', '" + Paid + "') "
                + " and left(CheckoutReference, len(@Prefix))=@Prefix order by ID ", new SqlParameter("@Prefix", referencePrefix));
        }

        public static bool SetCheckout(int id, string checkoutId, string clientTransactionId)
        {
            return Update(" update SumUpPayment set CheckoutId=@CheckoutId, ClientTransactionId=@ClientTxnId where ID=@ID ",
                new SqlParameter("@CheckoutId", checkoutId ?? ""), new SqlParameter("@ClientTxnId", clientTransactionId ?? ""), new SqlParameter("@ID", id));
        }

        public static bool SetInvoice(int id, int invoiceNo)
        {
            return Update(" update SumUpPayment set InvoiceNo=@InvoiceNo where ID=@ID ",
                new SqlParameter("@InvoiceNo", invoiceNo), new SqlParameter("@ID", id));
        }

        public static bool UpdateStatus(int id, string status, string transactionCode, string errorMessage = "")
        {
            return Update(" update SumUpPayment set Status=@Status, TransactionCode=@Code, ErrorMessage=@Err where ID=@ID ",
                new SqlParameter("@Status", status ?? ""), new SqlParameter("@Code", transactionCode ?? ""),
                new SqlParameter("@Err", Trim(errorMessage, 400)), new SqlParameter("@ID", id));
        }

        private const string Columns = " ID, InvoiceNo, CheckoutReference, CheckoutId, Amount, Currency, Status, TransactionCode, ErrorMessage, PayUrl, Method, ClientTransactionId, CreatedOn ";

        private static DataTable Query(string sql, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(SystemVariables.ConnectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                da.SelectCommand.Parameters.AddRange(parameters);
                da.Fill(dt);
            }
            return dt;
        }

        private static bool Update(string sql, params SqlParameter[] parameters)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(SystemVariables.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddRange(parameters);
                    con.Open();
                    return cmd.ExecuteNonQuery() == 1;
                }
            }
            catch (Exception) { return false; }
        }

        private static string Trim(string s, int max)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Length > max ? s.Substring(0, max) : s;
        }
    }
}
