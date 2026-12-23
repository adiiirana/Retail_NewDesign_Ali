/*
 purpose : Product variants (size/price/cost/qty), separate from Matrix
*/

using System;
using System.Data;
using System.Data.SqlClient;

namespace PosDataObject
{
    public class ProductVariant
    {
        private SqlConnection sqlConn;
        private int intProductID;
        private int intLoginUserID;
        private DataTable dtblVariants;
        private string strOptionName;

        public SqlConnection Connection
        {
            get { return sqlConn; }
            set { sqlConn = value; }
        }

        public int ProductID
        {
            get { return intProductID; }
            set { intProductID = value; }
        }

        public int LoginUserID
        {
            get { return intLoginUserID; }
            set { intLoginUserID = value; }
        }

        public string OptionName
        {
            get { return strOptionName; }
            set { strOptionName = value; }
        }

        public DataTable Variants
        {
            get { return dtblVariants; }
            set { dtblVariants = value; }
        }

        public DataTable FetchByProduct(int productId)
        {
            DataTable dtbl = new DataTable();
            dtbl.Columns.Add("ID", typeof(int));
            dtbl.Columns.Add("VariantName", typeof(string));
            dtbl.Columns.Add("SalePrice", typeof(double));
            dtbl.Columns.Add("Cost", typeof(double));
            dtbl.Columns.Add("QtyOnHand", typeof(double));
            dtbl.Columns.Add("OptionName", typeof(string));
            dtbl.Columns.Add("DisplayOrder", typeof(int));

            string sql = " select ID, OptionName, VariantName, SalePrice, Cost, QtyOnHand, DisplayOrder "
                       + " from ProductVariant where ProductID = @ProductID order by DisplayOrder, ID ";
            SqlCommand cmd = new SqlCommand(sql, sqlConn);
            cmd.Parameters.Add(new SqlParameter("@ProductID", SqlDbType.Int)).Value = productId;
            SqlDataReader reader = null;
            try
            {
                if (sqlConn.State == ConnectionState.Closed) sqlConn.Open();
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    dtbl.Rows.Add(
                        Functions.fnInt32(reader["ID"].ToString()),
                        reader["VariantName"].ToString(),
                        Functions.fnDouble(reader["SalePrice"].ToString()),
                        Functions.fnDouble(reader["Cost"].ToString()),
                        Functions.fnDouble(reader["QtyOnHand"].ToString()),
                        reader["OptionName"].ToString(),
                        Functions.fnInt32(reader["DisplayOrder"].ToString()));
                }
                reader.Close();
                cmd.Dispose();
                sqlConn.Close();
                return dtbl;
            }
            catch (SqlException)
            {
                if (reader != null && !reader.IsClosed) reader.Close();
                cmd.Dispose();
                if (sqlConn.State == ConnectionState.Open) sqlConn.Close();
                return dtbl;
            }
        }

        public string Save()
        {
            if (sqlConn.State == ConnectionState.Open) sqlConn.Close();
            sqlConn.Open();
            SqlTransaction tran = sqlConn.BeginTransaction();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = sqlConn;
            cmd.Transaction = tran;
            try
            {
                string keepIds = "0";
                int order = 0;
                double qtyTotal = 0;
                if (dtblVariants != null)
                {
                    foreach (DataRow dr in dtblVariants.Rows)
                    {
                        if (dr.RowState == DataRowState.Deleted) continue;
                        string name = dr["VariantName"].ToString().Trim();
                        if (name == "") continue;
                        order++;
                        double sale = Functions.fnDouble(dr["SalePrice"].ToString());
                        double cost = Functions.fnDouble(dr["Cost"].ToString());
                        double qty = Functions.fnDouble(dr["QtyOnHand"].ToString());
                        qtyTotal += qty;
                        int id = Functions.fnInt32(dr["ID"].ToString());
                        if (id > 0)
                        {
                            UpdateRow(cmd, id, name, sale, cost, qty, order);
                            keepIds += "," + id.ToString();
                        }
                        else
                        {
                            int newId = InsertRow(cmd, name, sale, cost, qty, order);
                            if (newId > 0) keepIds += "," + newId.ToString();
                        }
                    }
                }

                cmd.Parameters.Clear();
                cmd.CommandText = " delete from ProductVariant where ProductID = @ProductID and ID not in (" + keepIds + ") ";
                cmd.Parameters.Add(new SqlParameter("@ProductID", SqlDbType.Int)).Value = intProductID;
                cmd.ExecuteNonQuery();

                cmd.Parameters.Clear();
                cmd.CommandText = " update Product set QtyOnHand = @QtyOnHand, LastChangedBy = @LastChangedBy, LastChangedOn = @LastChangedOn, "
                                + " expflag = 'N', isUpdated = 1, UpdatedDate = GETDATE() where ID = @ID ";
                cmd.Parameters.Add(new SqlParameter("@QtyOnHand", SqlDbType.Float)).Value = qtyTotal;
                cmd.Parameters.Add(new SqlParameter("@LastChangedBy", SqlDbType.Int)).Value = intLoginUserID;
                cmd.Parameters.Add(new SqlParameter("@LastChangedOn", SqlDbType.DateTime)).Value = DateTime.Now;
                cmd.Parameters.Add(new SqlParameter("@ID", SqlDbType.Int)).Value = intProductID;
                cmd.ExecuteNonQuery();

                tran.Commit();
                cmd.Dispose();
                sqlConn.Close();
                return "";
            }
            catch (Exception ex)
            {
                try { tran.Rollback(); } catch { }
                cmd.Dispose();
                if (sqlConn.State == ConnectionState.Open) sqlConn.Close();
                return ex.Message;
            }
        }

        private void UpdateRow(SqlCommand cmd, int id, string name, double sale, double cost, double qty, int order)
        {
            cmd.Parameters.Clear();
            cmd.CommandText = " update ProductVariant set OptionName = @OptionName, VariantName = @VariantName, "
                            + " SalePrice = @SalePrice, Cost = @Cost, QtyOnHand = @QtyOnHand, DisplayOrder = @DisplayOrder, "
                            + " LastChangedBy = @LastChangedBy, LastChangedOn = @LastChangedOn where ID = @ID and ProductID = @ProductID ";
            AddRowParameters(cmd, name, sale, cost, qty, order);
            cmd.Parameters.Add(new SqlParameter("@ID", SqlDbType.Int)).Value = id;
            cmd.ExecuteNonQuery();
        }

        private int InsertRow(SqlCommand cmd, string name, double sale, double cost, double qty, int order)
        {
            cmd.Parameters.Clear();
            cmd.CommandText = " insert into ProductVariant (ProductID, OptionName, VariantName, SalePrice, Cost, QtyOnHand, DisplayOrder, "
                            + " CreatedBy, CreatedOn, LastChangedBy, LastChangedOn) "
                            + " values (@ProductID, @OptionName, @VariantName, @SalePrice, @Cost, @QtyOnHand, @DisplayOrder, "
                            + " @CreatedBy, @CreatedOn, @LastChangedBy, @LastChangedOn); select cast(SCOPE_IDENTITY() as int) ";
            AddRowParameters(cmd, name, sale, cost, qty, order);
            cmd.Parameters.Add(new SqlParameter("@CreatedBy", SqlDbType.Int)).Value = intLoginUserID;
            cmd.Parameters.Add(new SqlParameter("@CreatedOn", SqlDbType.DateTime)).Value = DateTime.Now;
            object result = cmd.ExecuteScalar();
            return Functions.fnInt32(Convert.ToString(result));
        }

        private void AddRowParameters(SqlCommand cmd, string name, double sale, double cost, double qty, int order)
        {
            cmd.Parameters.Add(new SqlParameter("@ProductID", SqlDbType.Int)).Value = intProductID;
            cmd.Parameters.Add(new SqlParameter("@OptionName", SqlDbType.NVarChar)).Value = strOptionName ?? "";
            cmd.Parameters.Add(new SqlParameter("@VariantName", SqlDbType.NVarChar)).Value = name;
            cmd.Parameters.Add(new SqlParameter("@SalePrice", SqlDbType.Float)).Value = sale;
            cmd.Parameters.Add(new SqlParameter("@Cost", SqlDbType.Float)).Value = cost;
            cmd.Parameters.Add(new SqlParameter("@QtyOnHand", SqlDbType.Float)).Value = qty;
            cmd.Parameters.Add(new SqlParameter("@DisplayOrder", SqlDbType.Int)).Value = order;
            cmd.Parameters.Add(new SqlParameter("@LastChangedBy", SqlDbType.Int)).Value = intLoginUserID;
            cmd.Parameters.Add(new SqlParameter("@LastChangedOn", SqlDbType.DateTime)).Value = DateTime.Now;
        }

        public static double FetchQty(SqlConnection conn, int variantId)
        {
            double qty = 0;
            SqlCommand cmd = new SqlCommand(" select QtyOnHand from ProductVariant where ID = @ID ", conn);
            cmd.Parameters.Add(new SqlParameter("@ID", SqlDbType.Int)).Value = variantId;
            bool opened = false;
            try
            {
                if (conn.State == ConnectionState.Closed) { conn.Open(); opened = true; }
                object result = cmd.ExecuteScalar();
                qty = Functions.fnDouble(Convert.ToString(result));
            }
            catch { qty = 0; }
            finally
            {
                cmd.Dispose();
                if (opened && conn.State == ConnectionState.Open) conn.Close();
            }
            return qty;
        }

        public static void UpdateQty(SqlCommand cmd, int variantId, double qtyDelta, int userId)
        {
            if (variantId <= 0) return;
            cmd.Parameters.Clear();
            cmd.CommandText = " update ProductVariant set QtyOnHand = QtyOnHand + @QtyOnHand, LastChangedBy = @LastChangedBy, LastChangedOn = @LastChangedOn "
                            + " where ID = @ID ";
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.Add(new SqlParameter("@QtyOnHand", SqlDbType.Float)).Value = qtyDelta;
            cmd.Parameters.Add(new SqlParameter("@LastChangedBy", SqlDbType.Int)).Value = userId;
            cmd.Parameters.Add(new SqlParameter("@LastChangedOn", SqlDbType.DateTime)).Value = DateTime.Now;
            cmd.Parameters.Add(new SqlParameter("@ID", SqlDbType.Int)).Value = variantId;
            cmd.ExecuteNonQuery();
        }

        public static void InsertItemLink(SqlCommand cmd, int itemId, int variantId, string optionName, string variantName, int userId)
        {
            if (itemId <= 0 || variantId <= 0) return;
            cmd.Parameters.Clear();
            cmd.CommandText = " insert into ItemVariant (ItemID, VariantID, OptionName, VariantName, CreatedBy, CreatedOn, LastChangedBy, LastChangedOn) "
                            + " values (@ItemID, @VariantID, @OptionName, @VariantName, @CreatedBy, @CreatedOn, @LastChangedBy, @LastChangedOn) ";
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.Add(new SqlParameter("@ItemID", SqlDbType.Int)).Value = itemId;
            cmd.Parameters.Add(new SqlParameter("@VariantID", SqlDbType.Int)).Value = variantId;
            cmd.Parameters.Add(new SqlParameter("@OptionName", SqlDbType.NVarChar)).Value = optionName ?? "";
            cmd.Parameters.Add(new SqlParameter("@VariantName", SqlDbType.NVarChar)).Value = variantName ?? "";
            cmd.Parameters.Add(new SqlParameter("@CreatedBy", SqlDbType.Int)).Value = userId;
            cmd.Parameters.Add(new SqlParameter("@CreatedOn", SqlDbType.DateTime)).Value = DateTime.Now;
            cmd.Parameters.Add(new SqlParameter("@LastChangedBy", SqlDbType.Int)).Value = userId;
            cmd.Parameters.Add(new SqlParameter("@LastChangedOn", SqlDbType.DateTime)).Value = DateTime.Now;
            cmd.ExecuteNonQuery();
        }
    }
}
