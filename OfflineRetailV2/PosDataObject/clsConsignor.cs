/*
 purpose : Data for Consignor (consignment providers)
*/

using System;
using System.Data.SqlClient;
using System.Data;

namespace PosDataObject
{
    public class Consignor
    {
        #region private variables

        private SqlConnection sqlConn;
        private string strDataObjectCulture_All;
        private string strDataObjectCulture_None;
        private int intID;
        private int intNewID;
        private int intLoginUserID;

        private string strConsignorID;
        private string strAccountNo;
        private string strName;
        private string strContact;
        private string strAddress1;
        private string strAddress2;
        private string strCity;
        private string strState;
        private string strCountry;
        private string strZip;
        private string strFax;
        private string strPhone;
        private string strEMail;
        private string strNotes;
        private double dblCommissionPercent;
        private string strIsActive;
        private string strConsignorType = "C";

        #endregion

        #region public properties

        public string DataObjectCulture_All
        {
            get { return strDataObjectCulture_All; }
            set { strDataObjectCulture_All = value; }
        }

        public string DataObjectCulture_None
        {
            get { return strDataObjectCulture_None; }
            set { strDataObjectCulture_None = value; }
        }

        public SqlConnection Connection
        {
            get { return sqlConn; }
            set { sqlConn = value; }
        }

        public int LoginUserID
        {
            get { return intLoginUserID; }
            set { intLoginUserID = value < 0 ? 1 : value; }
        }

        public int ID
        {
            get { return intID; }
            set { intID = value; }
        }

        public int NewID
        {
            get { return intNewID; }
            set { intNewID = value; }
        }

        public string ConsignorID
        {
            get { return strConsignorID; }
            set { strConsignorID = value; }
        }

        public string AccountNo
        {
            get { return strAccountNo; }
            set { strAccountNo = value; }
        }

        public string Name
        {
            get { return strName; }
            set { strName = value; }
        }

        public string Contact
        {
            get { return strContact; }
            set { strContact = value; }
        }

        public string Address1
        {
            get { return strAddress1; }
            set { strAddress1 = value; }
        }

        public string Address2
        {
            get { return strAddress2; }
            set { strAddress2 = value; }
        }

        public string City
        {
            get { return strCity; }
            set { strCity = value; }
        }

        public string State
        {
            get { return strState; }
            set { strState = value; }
        }

        public string Country
        {
            get { return strCountry; }
            set { strCountry = value; }
        }

        public string Zip
        {
            get { return strZip; }
            set { strZip = value; }
        }

        public string Fax
        {
            get { return strFax; }
            set { strFax = value; }
        }

        public string Phone
        {
            get { return strPhone; }
            set { strPhone = value; }
        }

        public string EMail
        {
            get { return strEMail; }
            set { strEMail = value; }
        }

        public string Notes
        {
            get { return strNotes; }
            set { strNotes = value; }
        }

        public double CommissionPercent
        {
            get { return dblCommissionPercent; }
            set { dblCommissionPercent = value; }
        }

        public string IsActive
        {
            get { return strIsActive; }
            set { strIsActive = value; }
        }

        /// <summary>P = Person, C = Company</summary>
        public string ConsignorType
        {
            get { return strConsignorType; }
            set { strConsignorType = value; }
        }

        #endregion

        #region Insert Data

        public string InsertData()
        {
            string strSQLComm = " insert into Consignor( ConsignorID,AccountNo,Name,Contact,Address1,Address2,City,State,Country,Zip, "
                              + " Fax,Phone,EMail,Notes,CommissionPercent,IsActive,ConsignorType,CreatedBy, CreatedOn, LastChangedBy, LastChangedOn, "
                              + " isPost, isUpdated) "
                              + " values ( @ConsignorID,@AccountNo,@Name,@Contact,@Address1,@Address2,@City,@State,@Country, "
                              + " @Zip,@Fax,@Phone,@EMail,@Notes,@CommissionPercent,@IsActive,@ConsignorType,@CreatedBy,@CreatedOn,@LastChangedBy,@LastChangedOn, "
                              + " 0, 0) "
                              + " select @@IDENTITY as ID ";

            SqlCommand objSQlComm = null;
            SqlTransaction objSQLTran = null;
            SqlDataReader objsqlReader = null;
            try
            {
                objSQlComm = new SqlCommand(strSQLComm, Connection);
                if (sqlConn.State == System.Data.ConnectionState.Closed) { sqlConn.Open(); }

                objSQLTran = Connection.BeginTransaction();
                objSQlComm.Transaction = objSQLTran;

                objSQlComm.Parameters.Add(new SqlParameter("@ConsignorID", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters.Add(new SqlParameter("@AccountNo", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters.Add(new SqlParameter("@Name", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters.Add(new SqlParameter("@Contact", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters.Add(new SqlParameter("@Address1", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters.Add(new SqlParameter("@Address2", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters.Add(new SqlParameter("@City", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters.Add(new SqlParameter("@State", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters.Add(new SqlParameter("@Country", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters.Add(new SqlParameter("@Zip", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters.Add(new SqlParameter("@Fax", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters.Add(new SqlParameter("@Phone", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters.Add(new SqlParameter("@EMail", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters.Add(new SqlParameter("@Notes", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters.Add(new SqlParameter("@CommissionPercent", System.Data.SqlDbType.Float));
                objSQlComm.Parameters.Add(new SqlParameter("@IsActive", System.Data.SqlDbType.Char));
                objSQlComm.Parameters.Add(new SqlParameter("@ConsignorType", System.Data.SqlDbType.Char));
                objSQlComm.Parameters.Add(new SqlParameter("@CreatedBy", System.Data.SqlDbType.Int));
                objSQlComm.Parameters.Add(new SqlParameter("@CreatedOn", System.Data.SqlDbType.DateTime));
                objSQlComm.Parameters.Add(new SqlParameter("@LastChangedBy", System.Data.SqlDbType.Int));
                objSQlComm.Parameters.Add(new SqlParameter("@LastChangedOn", System.Data.SqlDbType.DateTime));

                objSQlComm.Parameters["@ConsignorID"].Value = strConsignorID ?? "";
                objSQlComm.Parameters["@AccountNo"].Value = strAccountNo ?? "";
                objSQlComm.Parameters["@Name"].Value = strName ?? "";
                objSQlComm.Parameters["@Contact"].Value = strContact ?? "";
                objSQlComm.Parameters["@Address1"].Value = strAddress1 ?? "";
                objSQlComm.Parameters["@Address2"].Value = strAddress2 ?? "";
                objSQlComm.Parameters["@City"].Value = strCity ?? "";
                objSQlComm.Parameters["@State"].Value = strState ?? "";
                objSQlComm.Parameters["@Country"].Value = strCountry ?? "";
                objSQlComm.Parameters["@Zip"].Value = strZip ?? "";
                objSQlComm.Parameters["@Fax"].Value = strFax ?? "";
                objSQlComm.Parameters["@Phone"].Value = strPhone ?? "";
                objSQlComm.Parameters["@EMail"].Value = strEMail ?? "";
                objSQlComm.Parameters["@Notes"].Value = strNotes ?? "";
                objSQlComm.Parameters["@CommissionPercent"].Value = dblCommissionPercent;
                objSQlComm.Parameters["@IsActive"].Value = string.IsNullOrEmpty(strIsActive) ? "Y" : strIsActive;
                objSQlComm.Parameters["@ConsignorType"].Value = (strConsignorType == "P") ? "P" : "C";
                objSQlComm.Parameters["@CreatedBy"].Value = intLoginUserID;
                objSQlComm.Parameters["@CreatedOn"].Value = DateTime.Now;
                objSQlComm.Parameters["@LastChangedBy"].Value = intLoginUserID;
                objSQlComm.Parameters["@LastChangedOn"].Value = DateTime.Now;

                objsqlReader = objSQlComm.ExecuteReader();
                if (objsqlReader.Read())
                {
                    this.ID = Functions.fnInt32(objsqlReader["ID"]);
                }

                objsqlReader.Close();
                objsqlReader.Dispose();
                objSQLTran.Commit();
                objSQLTran.Dispose();
                objSQlComm.Dispose();
                sqlConn.Close();

                return "";
            }
            catch (SqlException SQLDBException)
            {
                string strErrMsg = SQLDBException.Message;
                if (objsqlReader != null) { objsqlReader.Close(); objsqlReader.Dispose(); }
                if (objSQLTran != null) { objSQLTran.Rollback(); objSQLTran.Dispose(); }
                if (objSQlComm != null) objSQlComm.Dispose();
                if (sqlConn != null) sqlConn.Close();
                return strErrMsg;
            }
        }

        #endregion

        #region Update Data

        public string UpdateData()
        {
            string strSQLComm = " update Consignor set ConsignorID=@ConsignorID,AccountNo=@AccountNo,Name=@Name,Contact=@Contact,Address1=@Address1, "
                              + " Address2=@Address2,City=@City,State=@State,Country=@Country,Zip=@Zip,Fax=@Fax,Phone=@Phone, "
                              + " EMail=@EMail,Notes=@Notes,CommissionPercent=@CommissionPercent,IsActive=@IsActive,ConsignorType=@ConsignorType,"
                              + " LastChangedBy=@LastChangedBy,LastChangedOn=@LastChangedOn, isUpdated = 1, UpdatedDate = GETDATE() where ID = @ID";

            SqlCommand objSQlComm = null;
            SqlTransaction objSQLTran = null;
            try
            {
                objSQlComm = new SqlCommand(strSQLComm, Connection);
                if (sqlConn.State == System.Data.ConnectionState.Closed) { sqlConn.Open(); }

                objSQLTran = Connection.BeginTransaction();
                objSQlComm.Transaction = objSQLTran;

                objSQlComm.Parameters.Add(new SqlParameter("@ID", System.Data.SqlDbType.Int));
                objSQlComm.Parameters.Add(new SqlParameter("@ConsignorID", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters.Add(new SqlParameter("@AccountNo", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters.Add(new SqlParameter("@Name", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters.Add(new SqlParameter("@Contact", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters.Add(new SqlParameter("@Address1", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters.Add(new SqlParameter("@Address2", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters.Add(new SqlParameter("@City", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters.Add(new SqlParameter("@State", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters.Add(new SqlParameter("@Country", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters.Add(new SqlParameter("@Zip", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters.Add(new SqlParameter("@Fax", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters.Add(new SqlParameter("@Phone", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters.Add(new SqlParameter("@EMail", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters.Add(new SqlParameter("@Notes", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters.Add(new SqlParameter("@CommissionPercent", System.Data.SqlDbType.Float));
                objSQlComm.Parameters.Add(new SqlParameter("@IsActive", System.Data.SqlDbType.Char));
                objSQlComm.Parameters.Add(new SqlParameter("@ConsignorType", System.Data.SqlDbType.Char));
                objSQlComm.Parameters.Add(new SqlParameter("@LastChangedBy", System.Data.SqlDbType.Int));
                objSQlComm.Parameters.Add(new SqlParameter("@LastChangedOn", System.Data.SqlDbType.DateTime));

                objSQlComm.Parameters["@ID"].Value = intID;
                objSQlComm.Parameters["@ConsignorID"].Value = strConsignorID ?? "";
                objSQlComm.Parameters["@AccountNo"].Value = strAccountNo ?? "";
                objSQlComm.Parameters["@Name"].Value = strName ?? "";
                objSQlComm.Parameters["@Contact"].Value = strContact ?? "";
                objSQlComm.Parameters["@Address1"].Value = strAddress1 ?? "";
                objSQlComm.Parameters["@Address2"].Value = strAddress2 ?? "";
                objSQlComm.Parameters["@City"].Value = strCity ?? "";
                objSQlComm.Parameters["@State"].Value = strState ?? "";
                objSQlComm.Parameters["@Country"].Value = strCountry ?? "";
                objSQlComm.Parameters["@Zip"].Value = strZip ?? "";
                objSQlComm.Parameters["@Fax"].Value = strFax ?? "";
                objSQlComm.Parameters["@Phone"].Value = strPhone ?? "";
                objSQlComm.Parameters["@EMail"].Value = strEMail ?? "";
                objSQlComm.Parameters["@Notes"].Value = strNotes ?? "";
                objSQlComm.Parameters["@CommissionPercent"].Value = dblCommissionPercent;
                objSQlComm.Parameters["@IsActive"].Value = string.IsNullOrEmpty(strIsActive) ? "Y" : strIsActive;
                objSQlComm.Parameters["@ConsignorType"].Value = (strConsignorType == "P") ? "P" : "C";
                objSQlComm.Parameters["@LastChangedBy"].Value = intLoginUserID;
                objSQlComm.Parameters["@LastChangedOn"].Value = DateTime.Now;

                objSQlComm.ExecuteNonQuery();

                objSQLTran.Commit();
                objSQLTran.Dispose();
                objSQlComm.Dispose();
                sqlConn.Close();

                return "";
            }
            catch (SqlException SQLDBException)
            {
                string strErrMsg = SQLDBException.Message;
                if (objSQLTran != null) { objSQLTran.Rollback(); objSQLTran.Dispose(); }
                if (objSQlComm != null) objSQlComm.Dispose();
                if (sqlConn != null) sqlConn.Close();
                return strErrMsg;
            }
        }

        #endregion

        #region Fetchdata

        public DataTable FetchData()
        {
            DataTable dtbl = new DataTable();
            string strSQLComm = " select ID,ConsignorID,Name,Contact,Address1,City,Phone,CommissionPercent,IsActive,"
                              + " ISNULL(ConsignorType,'C') as ConsignorType,"
                              + " CASE WHEN ISNULL(ConsignorType,'C') = 'P' THEN 'Person' ELSE 'Company' END as ConsignorTypeDisplay"
                              + " from Consignor ";

            SqlCommand objSQlComm = new SqlCommand(strSQLComm, sqlConn);
            SqlDataReader objSQLReader = null;

            try
            {
                if (sqlConn.State == System.Data.ConnectionState.Closed) { sqlConn.Open(); }
                objSQLReader = objSQlComm.ExecuteReader();

                dtbl.Columns.Add("ID", System.Type.GetType("System.String"));
                dtbl.Columns.Add("ConsignorID", System.Type.GetType("System.String"));
                dtbl.Columns.Add("ConsignorType", System.Type.GetType("System.String"));
                dtbl.Columns.Add("ConsignorTypeDisplay", System.Type.GetType("System.String"));
                dtbl.Columns.Add("Name", System.Type.GetType("System.String"));
                dtbl.Columns.Add("Contact", System.Type.GetType("System.String"));
                dtbl.Columns.Add("Address1", System.Type.GetType("System.String"));
                dtbl.Columns.Add("City", System.Type.GetType("System.String"));
                dtbl.Columns.Add("Phone", System.Type.GetType("System.String"));
                dtbl.Columns.Add("CommissionPercent", System.Type.GetType("System.String"));
                dtbl.Columns.Add("IsActive", System.Type.GetType("System.String"));

                while (objSQLReader.Read())
                {
                    dtbl.Rows.Add(new object[] {
                        objSQLReader["ID"].ToString(),
                        objSQLReader["ConsignorID"].ToString(),
                        objSQLReader["ConsignorType"].ToString(),
                        objSQLReader["ConsignorTypeDisplay"].ToString(),
                        objSQLReader["Name"].ToString(),
                        objSQLReader["Contact"].ToString(),
                        objSQLReader["Address1"].ToString(),
                        objSQLReader["City"].ToString(),
                        objSQLReader["Phone"].ToString(),
                        objSQLReader["CommissionPercent"].ToString(),
                        objSQLReader["IsActive"].ToString()
                    });
                }

                objSQLReader.Close();
                objSQLReader.Dispose();
                objSQlComm.Dispose();
                sqlConn.Close();
                return dtbl;
            }
            catch (SqlException)
            {
                if (objSQLReader != null) { objSQLReader.Close(); objSQLReader.Dispose(); }
                objSQlComm.Dispose();
                sqlConn.Close();
                return null;
            }
        }

        #endregion

        #region Show Record

        public DataTable ShowRecord(int intRecID)
        {
            DataTable dtbl = new DataTable();
            string strSQLComm = "select * from Consignor where ID = @ID";

            SqlCommand objSQlComm = new SqlCommand(strSQLComm, sqlConn);
            objSQlComm.Parameters.Add(new SqlParameter("@ID", System.Data.SqlDbType.Int));
            objSQlComm.Parameters["@ID"].Value = intRecID;
            SqlDataReader objSQLReader = null;

            try
            {
                if (sqlConn.State == System.Data.ConnectionState.Closed) { sqlConn.Open(); }
                objSQLReader = objSQlComm.ExecuteReader();
                dtbl.Load(objSQLReader);
                objSQLReader.Close();
                objSQLReader.Dispose();
                objSQlComm.Dispose();
                sqlConn.Close();
                return dtbl;
            }
            catch (SqlException)
            {
                if (objSQLReader != null) { objSQLReader.Close(); objSQLReader.Dispose(); }
                objSQlComm.Dispose();
                sqlConn.Close();
                return null;
            }
        }

        #endregion

        #region Delete

        public string DeleteRecord(int DeleteID)
        {
            string strSQLComm = " DELETE FROM Consignor WHERE ID = @ID";
            SqlCommand objSQlComm = null;
            SqlTransaction objSQLTran = null;
            try
            {
                objSQlComm = new SqlCommand(strSQLComm, Connection);
                if (sqlConn.State == System.Data.ConnectionState.Closed) { sqlConn.Open(); }
                objSQLTran = Connection.BeginTransaction();
                objSQlComm.Transaction = objSQLTran;
                objSQlComm.Parameters.Add(new SqlParameter("@ID", System.Data.SqlDbType.Int));
                objSQlComm.Parameters["@ID"].Value = DeleteID;
                objSQlComm.ExecuteNonQuery();
                objSQLTran.Commit();
                objSQLTran.Dispose();
                objSQlComm.Dispose();
                sqlConn.Close();
                return "";
            }
            catch (SqlException SQLDBException)
            {
                string strErrMsg = SQLDBException.Message;
                if (objSQLTran != null) { objSQLTran.Rollback(); objSQLTran.Dispose(); }
                if (objSQlComm != null) objSQlComm.Dispose();
                if (sqlConn != null) sqlConn.Close();
                return strErrMsg;
            }
        }

        #endregion

        #region Duplicate / existence

        public int DuplicateCount(string pConsignorID)
        {
            int intCount = 0;
            string strSQLComm = " select COUNT(*) AS RECCOUNT from Consignor where ConsignorID=@ConsignorID ";
            SqlCommand objSQlComm = null;
            SqlDataReader objsqlReader = null;
            try
            {
                objSQlComm = new SqlCommand(strSQLComm, Connection);
                objSQlComm.Parameters.Add(new SqlParameter("@ConsignorID", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters["@ConsignorID"].Value = pConsignorID;
                if (sqlConn.State == System.Data.ConnectionState.Closed) { sqlConn.Open(); }
                objsqlReader = objSQlComm.ExecuteReader();
                if (objsqlReader.Read())
                {
                    intCount = Functions.fnInt32(objsqlReader["RECCOUNT"]);
                }
                objsqlReader.Close();
                objsqlReader.Dispose();
                objSQlComm.Dispose();
                sqlConn.Close();
                return intCount;
            }
            catch (SqlException)
            {
                if (objsqlReader != null) { objsqlReader.Close(); objsqlReader.Dispose(); }
                if (objSQlComm != null) objSQlComm.Dispose();
                if (sqlConn != null) sqlConn.Close();
                return intCount;
            }
        }

        public int IsExistProduct(int consignID)
        {
            int intCount = 0;
            string strSQLComm = " select COUNT(*) AS RECCOUNT from Product where ConsignorID = @CID ";
            SqlCommand objSQlComm = null;
            SqlDataReader objsqlReader = null;
            try
            {
                objSQlComm = new SqlCommand(strSQLComm, Connection);
                objSQlComm.Parameters.Add(new SqlParameter("@CID", System.Data.SqlDbType.Int));
                objSQlComm.Parameters["@CID"].Value = consignID;
                if (sqlConn.State == System.Data.ConnectionState.Closed) { sqlConn.Open(); }
                objsqlReader = objSQlComm.ExecuteReader();
                if (objsqlReader.Read())
                {
                    intCount = Functions.fnInt32(objsqlReader["RECCOUNT"]);
                }
                objsqlReader.Close();
                objsqlReader.Dispose();
                objSQlComm.Dispose();
                sqlConn.Close();
                return intCount;
            }
            catch (SqlException)
            {
                if (objsqlReader != null) { objsqlReader.Close(); objsqlReader.Dispose(); }
                if (objSQlComm != null) objSQlComm.Dispose();
                if (sqlConn != null) sqlConn.Close();
                return intCount;
            }
        }

        #endregion

        #region Lookup

        public DataTable FetchLookupData()
        {
            DataTable dtbl = new DataTable();
            string strSQLComm = " select ID, ConsignorID, Name, Contact, CommissionPercent from Consignor where IsActive = 'Y' order by Name ";

            SqlCommand objSQlComm = new SqlCommand(strSQLComm, sqlConn);
            SqlDataReader objSQLReader = null;

            try
            {
                if (sqlConn.State == System.Data.ConnectionState.Closed) { sqlConn.Open(); }
                objSQLReader = objSQlComm.ExecuteReader();

                dtbl.Columns.Add("ID", System.Type.GetType("System.String"));
                dtbl.Columns.Add("ConsignorID", System.Type.GetType("System.String"));
                dtbl.Columns.Add("Name", System.Type.GetType("System.String"));
                dtbl.Columns.Add("Contact", System.Type.GetType("System.String"));
                dtbl.Columns.Add("CommissionPercent", System.Type.GetType("System.String"));

                // empty / none row
                dtbl.Rows.Add(new object[] { "0", "", strDataObjectCulture_None ?? "(None)", "", "0" });

                while (objSQLReader.Read())
                {
                    dtbl.Rows.Add(new object[] {
                        objSQLReader["ID"].ToString(),
                        objSQLReader["ConsignorID"].ToString(),
                        objSQLReader["Name"].ToString(),
                        objSQLReader["Contact"].ToString(),
                        objSQLReader["CommissionPercent"].ToString()
                    });
                }

                objSQLReader.Close();
                objSQLReader.Dispose();
                objSQlComm.Dispose();
                sqlConn.Close();
                return dtbl;
            }
            catch (SqlException)
            {
                if (objSQLReader != null) { objSQLReader.Close(); objSQLReader.Dispose(); }
                objSQlComm.Dispose();
                sqlConn.Close();
                return dtbl;
            }
        }

        /// <summary>
        /// Resolve consignor + effective store commission % for a product.
        /// Rate = product override if set, else consignors default. Commission is store-kept %.
        /// </summary>
        public bool GetConsignorForProduct(int productId, out int consignorId, out string consignorName, out double commissionPercent)
        {
            consignorId = 0;
            consignorName = "";
            commissionPercent = 0;
            if (productId <= 0) return false;
            if (sqlConn == null) return false;

            // NULL or 0 override = use consignors Store Commission %; only non-zero product override wins
            string strSQLComm = " select P.ConsignorID, C.Name, "
                              + " CASE WHEN P.ConsignorCommissionPercent IS NULL OR P.ConsignorCommissionPercent = 0 "
                              + "   THEN C.CommissionPercent ELSE P.ConsignorCommissionPercent END as Rate "
                              + " from Product P inner join Consignor C on C.ID = P.ConsignorID "
                              + " where P.ID = @PID and P.ConsignorID is not null and P.ConsignorID > 0 and C.IsActive = 'Y' ";

            SqlCommand objSQlComm = null;
            SqlDataReader objSQLReader = null;
            bool found = false;

            try
            {
                objSQlComm = new SqlCommand(strSQLComm, sqlConn);
                objSQlComm.Parameters.Add(new SqlParameter("@PID", System.Data.SqlDbType.Int));
                objSQlComm.Parameters["@PID"].Value = productId;

                bool openedHere = false;
                if (sqlConn.State == System.Data.ConnectionState.Closed)
                {
                    sqlConn.Open();
                    openedHere = true;
                }
                objSQLReader = objSQlComm.ExecuteReader();
                if (objSQLReader.Read())
                {
                    consignorId = Functions.fnInt32(objSQLReader["ConsignorID"].ToString());
                    consignorName = objSQLReader["Name"].ToString();
                    commissionPercent = Functions.fnDouble(objSQLReader["Rate"].ToString());
                    found = consignorId > 0;
                }
                objSQLReader.Close();
                objSQLReader.Dispose();
                objSQlComm.Dispose();
                if (openedHere) sqlConn.Close();
                return found;
            }
            catch (Exception)
            {
                if (objSQLReader != null) { try { objSQLReader.Close(); objSQLReader.Dispose(); } catch { } }
                if (objSQlComm != null) { try { objSQlComm.Dispose(); } catch { } }
                return false;
            }
        }

        /// <summary>Same lookup as GetConsignorForProduct but enlisted in an open connection/transaction (POS save).</summary>
        public static bool GetConsignorForProductOnCommand(SqlConnection conn, SqlTransaction tran, int productId,
            out int consignorId, out string consignorName, out double commissionPercent)
        {
            consignorId = 0;
            consignorName = "";
            commissionPercent = 0;
            if (conn == null || productId <= 0) return false;

            SqlCommand cmd = new SqlCommand(
                " select P.ConsignorID, C.Name, "
                + " CASE WHEN P.ConsignorCommissionPercent IS NULL OR P.ConsignorCommissionPercent = 0 "
                + "   THEN C.CommissionPercent ELSE P.ConsignorCommissionPercent END as Rate "
                + " from Product P inner join Consignor C on C.ID = P.ConsignorID "
                + " where P.ID = @PID and P.ConsignorID is not null and P.ConsignorID > 0 and C.IsActive = 'Y' ", conn, tran);
            cmd.Parameters.Add(new SqlParameter("@PID", System.Data.SqlDbType.Int)).Value = productId;
            SqlDataReader rdr = null;
            bool found = false;
            try
            {
                rdr = cmd.ExecuteReader();
                if (rdr.Read())
                {
                    consignorId = Functions.fnInt32(rdr["ConsignorID"].ToString());
                    consignorName = rdr["Name"].ToString();
                    commissionPercent = Functions.fnDouble(rdr["Rate"].ToString());
                    found = consignorId > 0;
                }
            }
            finally
            {
                if (rdr != null) { rdr.Close(); rdr.Dispose(); }
                cmd.Dispose();
            }
            return found;
        }

        #endregion

        #region Ledger

        /// <summary>
        /// Open balance owed by the shop to the consignor: SUM(S) - SUM(P) - SUM(R).
        /// S = sale earn, P = payout, R = space rental charge (consignor owes shop).
        /// A negative result means the consignor owes the shop (rent arrears). Shops with no rentals have SUM(R) = 0.
        /// </summary>
        public double GetOpenBalance(int consignId)
        {
            double bal = 0;
            if (consignId <= 0) return 0;
            string strSQLComm = " select "
                              + " ISNULL(SUM(CASE WHEN EntryType='S' THEN Amount ELSE 0 END),0) "
                              + " - ISNULL(SUM(CASE WHEN EntryType='P' THEN Amount ELSE 0 END),0) "
                              + " - ISNULL(SUM(CASE WHEN EntryType='R' THEN Amount ELSE 0 END),0) as Bal "
                              + " from ConsignorLedger where ConsignorID=@CID ";
            SqlCommand objSQlComm = null;
            SqlDataReader objSQLReader = null;
            try
            {
                objSQlComm = new SqlCommand(strSQLComm, sqlConn);
                objSQlComm.Parameters.Add(new SqlParameter("@CID", System.Data.SqlDbType.Int));
                objSQlComm.Parameters["@CID"].Value = consignId;
                if (sqlConn.State == System.Data.ConnectionState.Closed) { sqlConn.Open(); }
                objSQLReader = objSQlComm.ExecuteReader();
                if (objSQLReader.Read())
                    bal = Functions.fnDouble(objSQLReader["Bal"].ToString());
                objSQLReader.Close();
                objSQLReader.Dispose();
                objSQlComm.Dispose();
                sqlConn.Close();
            }
            catch
            {
                if (objSQLReader != null) { objSQLReader.Close(); objSQLReader.Dispose(); }
                if (objSQlComm != null) objSQlComm.Dispose();
                if (sqlConn != null) sqlConn.Close();
            }
            return bal;
        }

        /// <summary>
        /// Total overdue rent for active rentals (NextDueDate &lt;= today), summing one RentAmount per elapsed billing period.
        /// </summary>
        public double GetRentDueAmount(int consignId)
        {
            if (consignId <= 0) return 0;
            double total = 0;
            DateTime asOf = DateTime.Today;
            SqlCommand objSQlComm = null;
            SqlDataReader objSQLReader = null;
            try
            {
                if (sqlConn.State == System.Data.ConnectionState.Closed) { sqlConn.Open(); }
                objSQlComm = new SqlCommand(
                    " select R.RentAmount, R.BillingPeriod, R.StartDate, R.EndDate, R.NextDueDate "
                    + " from ConsignorSpaceRental R "
                    + " where R.ConsignorID=@CID and R.Status='A' and R.NextDueDate is not null "
                    + " and R.NextDueDate <= @AsOf and R.RentAmount > 0 ", sqlConn);
                objSQlComm.Parameters.Add(new SqlParameter("@CID", System.Data.SqlDbType.Int)).Value = consignId;
                objSQlComm.Parameters.Add(new SqlParameter("@AsOf", System.Data.SqlDbType.DateTime)).Value = asOf;
                objSQLReader = objSQlComm.ExecuteReader();
                while (objSQLReader.Read())
                {
                    double rent = Functions.fnDouble(objSQLReader["RentAmount"].ToString());
                    string period = objSQLReader["BillingPeriod"].ToString();
                    DateTime start;
                    DateTime next;
                    if (!TryReadDate(objSQLReader["StartDate"], out start)) continue;
                    if (!TryReadDate(objSQLReader["NextDueDate"], out next)) continue;
                    DateTime? end = null;
                    DateTime endVal;
                    if (TryReadDate(objSQLReader["EndDate"], out endVal)) end = endVal.Date;
                    next = next.Date;
                    start = start.Date;
                    int guard = 0;
                    while (next <= asOf && guard++ < 1000)
                    {
                        if (end.HasValue && next > end.Value) break;
                        total += rent;
                        next = AdvanceDueDate(start, next, period);
                    }
                }
                objSQLReader.Close();
                objSQLReader.Dispose();
                objSQlComm.Dispose();
                sqlConn.Close();
            }
            catch
            {
                if (objSQLReader != null) { objSQLReader.Close(); objSQLReader.Dispose(); }
                if (objSQlComm != null) objSQlComm.Dispose();
                if (sqlConn != null) sqlConn.Close();
            }
            return total;
        }

        /// <summary>
        /// POS Receive Rent – Deduct from Balance: post ledger R for the amount and advance NextDueDate
        /// for fully covered overdue periods. Does not affect till.
        /// Ledger R + dues advance run in one transaction (both succeed or neither).
        /// </summary>
        public string SettleRentFromBalance(int consignId, double amount)
        {
            if (consignId <= 0) return "Select a consignor.";
            if (amount <= 0) return "Enter a rent amount greater than zero.";
            if (sqlConn == null) return "Database connection is not available.";

            double bal = GetOpenBalance(consignId);
            if (amount > bal + 0.0001)
                return "Deduct amount cannot exceed the open balance.";

            SqlTransaction tran = null;
            try
            {
                if (sqlConn.State == System.Data.ConnectionState.Closed) sqlConn.Open();
                tran = sqlConn.BeginTransaction();

                InsertLedgerEntryOnCommand(null, sqlConn, tran, consignId, "R", amount, 0, 0, 0,
                    null, "Rent - deducted from balance", intLoginUserID);

                string err = AdvanceRentDuesForAmountOnCommand(sqlConn, tran, consignId, amount, intLoginUserID);
                if (!string.IsNullOrEmpty(err))
                {
                    tran.Rollback();
                    tran.Dispose();
                    tran = null;
                    sqlConn.Close();
                    return err;
                }

                tran.Commit();
                tran.Dispose();
                tran = null;
                sqlConn.Close();
                return "";
            }
            catch (Exception ex)
            {
                if (tran != null)
                {
                    try { tran.Rollback(); } catch { }
                    try { tran.Dispose(); } catch { }
                }
                if (sqlConn != null && sqlConn.State == System.Data.ConnectionState.Open)
                    sqlConn.Close();
                return ex.Message;
            }
        }

        /// <summary>Parse a date from a reader/row value; returns false for null/invalid.</summary>
        private static bool TryReadDate(object value, out DateTime date)
        {
            date = DateTime.MinValue;
            if (value == null || value == DBNull.Value) return false;
            if (value is DateTime)
            {
                date = ((DateTime)value).Date;
                return true;
            }
            return DateTime.TryParse(value.ToString(), out date);
        }

        /// <summary>
        /// Advance NextDueDate on active overdue rentals for each full period covered by <paramref name="amount"/>.
        /// Partial remainder that does not cover a full period does not advance that period.
        /// </summary>
        public string AdvanceRentDuesForAmount(int consignId, double amount)
        {
            if (consignId <= 0 || amount <= 0.0001) return "";

            DateTime asOf = DateTime.Today;
            DataTable due = new DataTable();
            SqlCommand objSQlComm = null;
            SqlDataReader objSQLReader = null;
            try
            {
                if (sqlConn.State == System.Data.ConnectionState.Closed) { sqlConn.Open(); }
                objSQlComm = new SqlCommand(
                    " select R.ID, R.RentAmount, R.BillingPeriod, R.StartDate, R.EndDate, R.NextDueDate "
                    + " from ConsignorSpaceRental R "
                    + " where R.ConsignorID=@CID and R.Status='A' and R.NextDueDate is not null "
                    + " and R.NextDueDate <= @AsOf and R.RentAmount > 0 order by R.NextDueDate, R.ID ", sqlConn);
                objSQlComm.Parameters.Add(new SqlParameter("@CID", System.Data.SqlDbType.Int)).Value = consignId;
                objSQlComm.Parameters.Add(new SqlParameter("@AsOf", System.Data.SqlDbType.DateTime)).Value = asOf;
                objSQLReader = objSQlComm.ExecuteReader();
                due.Load(objSQLReader);
                objSQLReader.Close();
                objSQLReader.Dispose();
                objSQLReader = null;
                objSQlComm.Dispose();
                objSQlComm = null;
                sqlConn.Close();
            }
            catch (SqlException ex)
            {
                if (objSQLReader != null) { objSQLReader.Close(); objSQLReader.Dispose(); }
                if (objSQlComm != null) objSQlComm.Dispose();
                if (sqlConn != null) sqlConn.Close();
                return ex.Message;
            }

            double remaining = amount;
            foreach (DataRow dr in due.Rows)
            {
                if (remaining < 0.0001) break;
                int rentalId = Functions.fnInt32(dr["ID"].ToString());
                double rent = Functions.fnDouble(dr["RentAmount"].ToString());
                if (rent <= 0) continue;
                string period = dr["BillingPeriod"].ToString();
                DateTime start;
                DateTime next;
                if (!TryReadDate(dr["StartDate"], out start)) continue;
                if (!TryReadDate(dr["NextDueDate"], out next)) continue;
                DateTime? end = null;
                DateTime endVal;
                if (TryReadDate(dr["EndDate"], out endVal)) end = endVal.Date;
                next = next.Date;
                start = start.Date;
                string status = "A";
                bool changed = false;
                int guard = 0;
                while (next <= asOf && remaining + 0.0001 >= rent && guard++ < 1000)
                {
                    if (end.HasValue && next > end.Value) { status = "E"; break; }
                    remaining -= rent;
                    next = AdvanceDueDate(start, next, period);
                    changed = true;
                }
                if (end.HasValue && next > end.Value) status = "E";
                if (!changed) continue;

                SqlTransaction objSQLTran = null;
                try
                {
                    if (sqlConn.State == System.Data.ConnectionState.Closed) { sqlConn.Open(); }
                    objSQLTran = Connection.BeginTransaction();
                    objSQlComm = new SqlCommand(
                        " update ConsignorSpaceRental set NextDueDate=@Next, Status=@Status, "
                        + " LastChangedBy=@User, LastChangedOn=GETDATE() where ID=@ID ", Connection, objSQLTran);
                    objSQlComm.Parameters.Add(new SqlParameter("@Next", System.Data.SqlDbType.DateTime)).Value =
                        status == "E" ? DBNull.Value : (object)next;
                    objSQlComm.Parameters.Add(new SqlParameter("@Status", System.Data.SqlDbType.Char)).Value = status;
                    objSQlComm.Parameters.Add(new SqlParameter("@User", System.Data.SqlDbType.Int)).Value =
                        intLoginUserID > 0 ? intLoginUserID : 1;
                    objSQlComm.Parameters.Add(new SqlParameter("@ID", System.Data.SqlDbType.Int)).Value = rentalId;
                    objSQlComm.ExecuteNonQuery();
                    objSQlComm.Dispose();
                    objSQlComm = null;
                    objSQLTran.Commit();
                    objSQLTran.Dispose();
                    sqlConn.Close();
                }
                catch (SqlException ex)
                {
                    if (objSQlComm != null) objSQlComm.Dispose();
                    if (objSQLTran != null) { objSQLTran.Rollback(); objSQLTran.Dispose(); }
                    if (sqlConn != null) sqlConn.Close();
                    return ex.Message;
                }
            }
            return "";
        }

        /// <summary>Advance dues after cash rent finalize (same rules as balance deduct).</summary>
        public static string AdvanceRentDuesForAmountOnCommand(SqlConnection conn, SqlTransaction tran, int consignId,
            double amount, int loginUserId)
        {
            if (consignId <= 0 || amount <= 0.0001) return "";
            if (conn == null) return "Database connection is not available.";

            try
            {
                DateTime asOf = DateTime.Today;
                DataTable due = new DataTable();
                SqlCommand cmd = new SqlCommand(
                    " select R.ID, R.RentAmount, R.BillingPeriod, R.StartDate, R.EndDate, R.NextDueDate "
                    + " from ConsignorSpaceRental R "
                    + " where R.ConsignorID=@CID and R.Status='A' and R.NextDueDate is not null "
                    + " and R.NextDueDate <= @AsOf and R.RentAmount > 0 order by R.NextDueDate, R.ID ", conn, tran);
                cmd.Parameters.Add(new SqlParameter("@CID", System.Data.SqlDbType.Int)).Value = consignId;
                cmd.Parameters.Add(new SqlParameter("@AsOf", System.Data.SqlDbType.DateTime)).Value = asOf;
                SqlDataReader rdr = cmd.ExecuteReader();
                due.Load(rdr);
                rdr.Close();
                rdr.Dispose();
                cmd.Dispose();

                double remaining = amount;
                foreach (DataRow dr in due.Rows)
                {
                    if (remaining < 0.0001) break;
                    int rentalId = Functions.fnInt32(dr["ID"].ToString());
                    double rent = Functions.fnDouble(dr["RentAmount"].ToString());
                    if (rent <= 0) continue;
                    string period = dr["BillingPeriod"].ToString();
                    DateTime start;
                    DateTime next;
                    if (!TryReadDate(dr["StartDate"], out start)) continue;
                    if (!TryReadDate(dr["NextDueDate"], out next)) continue;
                    DateTime? end = null;
                    DateTime endVal;
                    if (TryReadDate(dr["EndDate"], out endVal)) end = endVal.Date;
                    next = next.Date;
                    start = start.Date;
                    string status = "A";
                    bool changed = false;
                    int guard = 0;
                    while (next <= asOf && remaining + 0.0001 >= rent && guard++ < 1000)
                    {
                        if (end.HasValue && next > end.Value) { status = "E"; break; }
                        remaining -= rent;
                        next = AdvanceDueDate(start, next, period);
                        changed = true;
                    }
                    if (end.HasValue && next > end.Value) status = "E";
                    if (!changed) continue;

                    cmd = new SqlCommand(
                        " update ConsignorSpaceRental set NextDueDate=@Next, Status=@Status, "
                        + " LastChangedBy=@User, LastChangedOn=GETDATE() where ID=@ID ", conn, tran);
                    cmd.Parameters.Add(new SqlParameter("@Next", System.Data.SqlDbType.DateTime)).Value =
                        status == "E" ? DBNull.Value : (object)next;
                    cmd.Parameters.Add(new SqlParameter("@Status", System.Data.SqlDbType.Char)).Value = status;
                    cmd.Parameters.Add(new SqlParameter("@User", System.Data.SqlDbType.Int)).Value = loginUserId > 0 ? loginUserId : 1;
                    cmd.Parameters.Add(new SqlParameter("@ID", System.Data.SqlDbType.Int)).Value = rentalId;
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                }
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>EntryType: S = sale earn, P = payout, R = rent deducted from balance, C = rent collected via Pay Now / till tender (excluded from open balance).</summary>
        public string InsertLedgerEntry(int consignId, string entryType, double amount,
            int itemId, int invoiceNo, int transactionNo, string tenderName, string notes, int createdBy)
        {
            if (consignId <= 0 || Math.Abs(amount) < 0.0000001) return "";
            entryType = string.IsNullOrEmpty(entryType) ? "S" : entryType.Trim().ToUpper();
            if (entryType != "S" && entryType != "P" && entryType != "R" && entryType != "C") return "Invalid ledger entry type.";
            string strSQLComm = " insert into ConsignorLedger "
                              + " (ConsignorID,EntryType,Amount,ItemID,InvoiceNo,TransactionNo,TenderName,Notes,CreatedBy,CreatedOn) "
                              + " values (@ConsignorID,@EntryType,@Amount,@ItemID,@InvoiceNo,@TransactionNo,@TenderName,@Notes,@CreatedBy,GETDATE()) ";
            SqlCommand objSQlComm = null;
            try
            {
                objSQlComm = new SqlCommand(strSQLComm, sqlConn);
                if (sqlConn.State == System.Data.ConnectionState.Closed) { sqlConn.Open(); }
                objSQlComm.Parameters.Add(new SqlParameter("@ConsignorID", System.Data.SqlDbType.Int));
                objSQlComm.Parameters.Add(new SqlParameter("@EntryType", System.Data.SqlDbType.Char));
                objSQlComm.Parameters.Add(new SqlParameter("@Amount", System.Data.SqlDbType.Float));
                objSQlComm.Parameters.Add(new SqlParameter("@ItemID", System.Data.SqlDbType.Int));
                objSQlComm.Parameters.Add(new SqlParameter("@InvoiceNo", System.Data.SqlDbType.Int));
                objSQlComm.Parameters.Add(new SqlParameter("@TransactionNo", System.Data.SqlDbType.Int));
                objSQlComm.Parameters.Add(new SqlParameter("@TenderName", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters.Add(new SqlParameter("@Notes", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters.Add(new SqlParameter("@CreatedBy", System.Data.SqlDbType.Int));
                objSQlComm.Parameters["@ConsignorID"].Value = consignId;
                objSQlComm.Parameters["@EntryType"].Value = entryType ?? "S";
                objSQlComm.Parameters["@Amount"].Value = amount;
                objSQlComm.Parameters["@ItemID"].Value = itemId > 0 ? (object)itemId : DBNull.Value;
                objSQlComm.Parameters["@InvoiceNo"].Value = invoiceNo > 0 ? (object)invoiceNo : DBNull.Value;
                objSQlComm.Parameters["@TransactionNo"].Value = transactionNo > 0 ? (object)transactionNo : DBNull.Value;
                objSQlComm.Parameters["@TenderName"].Value = (object)tenderName ?? DBNull.Value;
                objSQlComm.Parameters["@Notes"].Value = (object)notes ?? DBNull.Value;
                objSQlComm.Parameters["@CreatedBy"].Value = createdBy > 0 ? (object)createdBy : DBNull.Value;
                objSQlComm.ExecuteNonQuery();
                objSQlComm.Dispose();
                sqlConn.Close();
                return "";
            }
            catch (SqlException ex)
            {
                if (objSQlComm != null) objSQlComm.Dispose();
                if (sqlConn != null) sqlConn.Close();
                return ex.Message;
            }
        }

        /// <summary>Insert ledger entry using an existing open command/transaction (sale finalize).</summary>
        public static void InsertLedgerEntryOnCommand(SqlCommand cmdTemplate, SqlConnection conn, SqlTransaction tran,
            int consignId, string entryType, double amount, int itemId, int invoiceNo, int transactionNo,
            string tenderName, string notes, int createdBy)
        {
            if (consignId <= 0 || Math.Abs(amount) < 0.0000001) return;
            SqlCommand cmd = new SqlCommand(
                " insert into ConsignorLedger "
                + " (ConsignorID,EntryType,Amount,ItemID,InvoiceNo,TransactionNo,TenderName,Notes,CreatedBy,CreatedOn) "
                + " values (@ConsignorID,@EntryType,@Amount,@ItemID,@InvoiceNo,@TransactionNo,@TenderName,@Notes,@CreatedBy,GETDATE()) ",
                conn, tran);
            cmd.Parameters.Add(new SqlParameter("@ConsignorID", System.Data.SqlDbType.Int)).Value = consignId;
            cmd.Parameters.Add(new SqlParameter("@EntryType", System.Data.SqlDbType.Char)).Value = entryType ?? "S";
            cmd.Parameters.Add(new SqlParameter("@Amount", System.Data.SqlDbType.Float)).Value = amount;
            cmd.Parameters.Add(new SqlParameter("@ItemID", System.Data.SqlDbType.Int)).Value = itemId > 0 ? (object)itemId : DBNull.Value;
            cmd.Parameters.Add(new SqlParameter("@InvoiceNo", System.Data.SqlDbType.Int)).Value = invoiceNo > 0 ? (object)invoiceNo : DBNull.Value;
            cmd.Parameters.Add(new SqlParameter("@TransactionNo", System.Data.SqlDbType.Int)).Value = transactionNo > 0 ? (object)transactionNo : DBNull.Value;
            cmd.Parameters.Add(new SqlParameter("@TenderName", System.Data.SqlDbType.NVarChar)).Value = (object)tenderName ?? DBNull.Value;
            cmd.Parameters.Add(new SqlParameter("@Notes", System.Data.SqlDbType.NVarChar)).Value = (object)notes ?? DBNull.Value;
            cmd.Parameters.Add(new SqlParameter("@CreatedBy", System.Data.SqlDbType.Int)).Value = createdBy > 0 ? (object)createdBy : DBNull.Value;
            cmd.ExecuteNonQuery();
            cmd.Dispose();
        }

        /// <summary>
        /// Void support: insert offsetting 'S' ledger rows (audit-friendly, no deletes) so the net sale earnings
        /// of each consignor/item on the invoice become zero. Safe to call more than once.
        /// </summary>
        public static void ReverseInvoiceLedgerOnCommand(SqlConnection conn, SqlTransaction tran, int invoiceNo, int createdBy)
        {
            if (invoiceNo <= 0) return;
            SqlCommand cmd = new SqlCommand(
                " insert into ConsignorLedger (ConsignorID,EntryType,Amount,ItemID,InvoiceNo,TransactionNo,Notes,CreatedBy,CreatedOn) "
                + " select ConsignorID,'S',-SUM(Amount),ItemID,InvoiceNo,MAX(TransactionNo),N'Void reversal',@CreatedBy,GETDATE() "
                + " from ConsignorLedger where InvoiceNo=@InvoiceNo and EntryType='S' "
                + " group by ConsignorID,ItemID,InvoiceNo having ABS(SUM(Amount)) > 0.0000001 ",
                conn, tran);
            cmd.Parameters.Add(new SqlParameter("@InvoiceNo", System.Data.SqlDbType.Int)).Value = invoiceNo;
            cmd.Parameters.Add(new SqlParameter("@CreatedBy", System.Data.SqlDbType.Int)).Value = createdBy > 0 ? (object)createdBy : DBNull.Value;
            cmd.ExecuteNonQuery();
            cmd.Dispose();
        }

        public DataTable FetchSalesHistory(int consignId)
        {
            DataTable dtbl = new DataTable();
            string strSQLComm = " select i.ID, " + PosDataObject.POS.ShownInvoiceNo("inv") + " as InvoiceNo, t.TransDate, i.SKU, i.Description, i.Qty, "
                              + " ISNULL(i.ConsignorAmount,0) as Payable, ISNULL(i.ConsignorCommissionAmount,0) as StoreComm "
                              + " from Item i "
                              + " inner join Invoice inv on inv.ID = i.InvoiceNo "
                              + " inner join Trans t on t.ID = inv.TransactionNo "
                              + " where i.ConsignorID = @CID and ISNULL(i.ProductType,'') <> 'N' "
                              + " and ISNULL(i.ConsignorAmount,0) <> 0 "
                              + " and inv.ID not in (select InvoiceNo from VoidInv) "
                              + " order by t.TransDate desc, i.ID desc ";
            SqlCommand objSQlComm = new SqlCommand(strSQLComm, sqlConn);
            objSQlComm.Parameters.Add(new SqlParameter("@CID", System.Data.SqlDbType.Int));
            objSQlComm.Parameters["@CID"].Value = consignId;
            SqlDataReader objSQLReader = null;
            try
            {
                if (sqlConn.State == System.Data.ConnectionState.Closed) { sqlConn.Open(); }
                objSQLReader = objSQlComm.ExecuteReader();
                dtbl.Load(objSQLReader);
                objSQLReader.Close();
                objSQLReader.Dispose();
                objSQlComm.Dispose();
                sqlConn.Close();
                return dtbl;
            }
            catch
            {
                if (objSQLReader != null) { objSQLReader.Close(); objSQLReader.Dispose(); }
                objSQlComm.Dispose();
                sqlConn.Close();
                return dtbl;
            }
        }

        /// <summary>
        /// True when any non-deleted product assigned to a consignor still has QtyOnHand &gt; 0.
        /// Used to block turning consignment off in settings until all consigned stock is cleared.
        /// </summary>
        public bool HasConsignedQtyOnHand()
        {
            SqlCommand objSQlComm = null;
            SqlDataReader objSQLReader = null;
            try
            {
                if (sqlConn.State == System.Data.ConnectionState.Closed) { sqlConn.Open(); }
                objSQlComm = new SqlCommand(
                    " select top 1 1 from Product "
                    + " where ConsignorID is not null and ConsignorID > 0 "
                    + " and ISNULL(IsDeleted,0) = 0 and ISNULL(QtyOnHand,0) > 0 ", sqlConn);
                objSQLReader = objSQlComm.ExecuteReader();
                bool found = objSQLReader.Read();
                objSQLReader.Close();
                objSQLReader.Dispose();
                objSQlComm.Dispose();
                sqlConn.Close();
                return found;
            }
            catch
            {
                if (objSQLReader != null) { objSQLReader.Close(); objSQLReader.Dispose(); }
                if (objSQlComm != null) objSQlComm.Dispose();
                if (sqlConn != null) sqlConn.Close();
                return true; // fail closed: do not allow disable if the check cannot run
            }
        }

        /// <summary>
        /// Products assigned to the consignor with their current on-hand quantity (provider inventory view).
        /// </summary>
        public DataTable FetchConsignorStock(int consignId)
        {
            DataTable dtbl = new DataTable();
            string strSQLComm = " select p.ID, p.SKU, p.Description, ISNULL(p.QtyOnHand,0) as QtyOnHand "
                              + " from Product p "
                              + " where p.ConsignorID = @CID and ISNULL(p.IsDeleted,0) = 0 "
                              + " order by p.SKU ";
            SqlCommand objSQlComm = new SqlCommand(strSQLComm, sqlConn);
            objSQlComm.Parameters.Add(new SqlParameter("@CID", System.Data.SqlDbType.Int));
            objSQlComm.Parameters["@CID"].Value = consignId;
            SqlDataReader objSQLReader = null;
            try
            {
                if (sqlConn.State == System.Data.ConnectionState.Closed) { sqlConn.Open(); }
                objSQLReader = objSQlComm.ExecuteReader();
                dtbl.Load(objSQLReader);
                objSQLReader.Close();
                objSQLReader.Dispose();
                objSQlComm.Dispose();
                sqlConn.Close();
                return dtbl;
            }
            catch
            {
                if (objSQLReader != null) { objSQLReader.Close(); objSQLReader.Dispose(); }
                objSQlComm.Dispose();
                sqlConn.Close();
                return dtbl;
            }
        }

        public void UpdateLedgerTenderName(int invoiceNo, string tenderName)
        {
            if (invoiceNo <= 0 || string.IsNullOrWhiteSpace(tenderName)) return;
            SqlCommand objSQlComm = null;
            try
            {
                string strSQLComm = " update ConsignorLedger set TenderName=@TenderName "
                                  + " where InvoiceNo=@InvoiceNo and EntryType='P' ";
                objSQlComm = new SqlCommand(strSQLComm, sqlConn);
                objSQlComm.Parameters.Add(new SqlParameter("@TenderName", System.Data.SqlDbType.NVarChar));
                objSQlComm.Parameters.Add(new SqlParameter("@InvoiceNo", System.Data.SqlDbType.Int));
                objSQlComm.Parameters["@TenderName"].Value = tenderName;
                objSQlComm.Parameters["@InvoiceNo"].Value = invoiceNo;
                if (sqlConn.State == System.Data.ConnectionState.Closed) { sqlConn.Open(); }
                objSQlComm.ExecuteNonQuery();
                objSQlComm.Dispose();
                sqlConn.Close();
            }
            catch
            {
                if (objSQlComm != null) objSQlComm.Dispose();
                if (sqlConn != null) sqlConn.Close();
            }
        }

        public DataTable FetchPaymentHistory(int consignId)
        {
            DataTable dtbl = new DataTable();
            string strSQLComm = " select ID, CreatedOn, Amount, TenderName, InvoiceNo, TransactionNo, Notes "
                              + " from ConsignorLedger where ConsignorID=@CID and EntryType='P' "
                              + " order by CreatedOn desc, ID desc ";
            SqlCommand objSQlComm = new SqlCommand(strSQLComm, sqlConn);
            objSQlComm.Parameters.Add(new SqlParameter("@CID", System.Data.SqlDbType.Int));
            objSQlComm.Parameters["@CID"].Value = consignId;
            SqlDataReader objSQLReader = null;
            try
            {
                if (sqlConn.State == System.Data.ConnectionState.Closed) { sqlConn.Open(); }
                objSQLReader = objSQlComm.ExecuteReader();
                dtbl.Load(objSQLReader);
                objSQLReader.Close();
                objSQLReader.Dispose();
                objSQlComm.Dispose();
                sqlConn.Close();
                return dtbl;
            }
            catch
            {
                if (objSQLReader != null) { objSQLReader.Close(); objSQLReader.Dispose(); }
                objSQlComm.Dispose();
                sqlConn.Close();
                return dtbl;
            }
        }

        public DataTable FetchPOSLookup()
        {
            DataTable dtbl = new DataTable();
            string strSQLComm = " select ID, ConsignorID, Name, Contact, Phone, "
                              + " ISNULL(ConsignorType,'C') as ConsignorType, "
                              + " CASE WHEN ISNULL(ConsignorType,'C')='P' THEN 'Person' ELSE 'Company' END as ConsignorTypeDisplay "
                              + " from Consignor where IsActive='Y' order by Name ";
            SqlCommand objSQlComm = new SqlCommand(strSQLComm, sqlConn);
            SqlDataReader objSQLReader = null;
            try
            {
                if (sqlConn.State == System.Data.ConnectionState.Closed) { sqlConn.Open(); }
                objSQLReader = objSQlComm.ExecuteReader();
                dtbl.Load(objSQLReader);
                objSQLReader.Close();
                objSQLReader.Dispose();
                objSQlComm.Dispose();
                sqlConn.Close();
                return dtbl;
            }
            catch
            {
                if (objSQLReader != null) { objSQLReader.Close(); objSQLReader.Dispose(); }
                objSQlComm.Dispose();
                sqlConn.Close();
                return dtbl;
            }
        }

        #endregion

        #region Ledger / statement (S, P, R)

        private static string LedgerTypeLabel(string entryType)
        {
            switch (entryType)
            {
                case "S": return "Sale";
                case "P": return "Payout";
                case "R": return "Rent";
                case "C": return "Rent Paid (Pay Now)";
                case "O": return "Opening Balance";
                default: return entryType;
            }
        }

        /// <summary>Signed effect on the amount the shop owes the consignor: S +, P -, R -. C (Pay Now / till rent) does not affect balance.</summary>
        private static double LedgerSignedAmount(string entryType, double amount)
        {
            if (entryType == "S" || entryType == "O") return amount;
            if (entryType == "P" || entryType == "R") return -amount;
            return 0;
        }

        /// <summary>All ledger rows (S sale earn, P payout, R rent deduct, C cash rent) for a consignor, newest first.</summary>
        public DataTable FetchLedger(int consignId)
        {
            DataTable dtbl = new DataTable();
            string strSQLComm = " select ID, CreatedOn, EntryType, "
                              + " CASE EntryType WHEN 'S' THEN N'Sale' WHEN 'P' THEN N'Payout' WHEN 'R' THEN N'Rent' WHEN 'C' THEN N'Rent Paid (Pay Now)' ELSE EntryType END as TypeLabel, "
                              + " Amount, "
                              + " CASE EntryType WHEN 'S' THEN Amount WHEN 'P' THEN -Amount WHEN 'R' THEN -Amount ELSE 0 END as SignedAmount, "
                              + " TenderName, InvoiceNo, TransactionNo, RentalID, DueDate, Notes "
                              + " from ConsignorLedger where ConsignorID=@CID "
                              + " order by CreatedOn desc, ID desc ";
            SqlCommand objSQlComm = new SqlCommand(strSQLComm, sqlConn);
            objSQlComm.Parameters.Add(new SqlParameter("@CID", System.Data.SqlDbType.Int));
            objSQlComm.Parameters["@CID"].Value = consignId;
            SqlDataReader objSQLReader = null;
            try
            {
                if (sqlConn.State == System.Data.ConnectionState.Closed) { sqlConn.Open(); }
                objSQLReader = objSQlComm.ExecuteReader();
                dtbl.Load(objSQLReader);
                objSQLReader.Close();
                objSQLReader.Dispose();
                objSQlComm.Dispose();
                sqlConn.Close();
                return dtbl;
            }
            catch
            {
                if (objSQLReader != null) { objSQLReader.Close(); objSQLReader.Dispose(); }
                objSQlComm.Dispose();
                sqlConn.Close();
                return dtbl;
            }
        }

        /// <summary>
        /// Consignor statement for a date range (consignId = 0 for all consignors): an opening balance row
        /// followed by sales (S), rent charges (R) and payouts (P) with a running payable balance.
        /// Balance = shop owes consignor = S - P - R (negative = consignor owes shop).
        /// Columns: ConsignorKey, ConsignorName, ConsignorID, EntryDate, TypeLabel, Reference, Description,
        /// SaleAmount, RentAmount, PayoutAmount, Balance, ClosingBalance.
        /// </summary>
        public DataTable FetchConsignorStatementData(int consignId, DateTime from, DateTime to)
        {
            DataTable dtbl = new DataTable();
            dtbl.Columns.Add("ConsignorKey", System.Type.GetType("System.String"));
            dtbl.Columns.Add("ConsignorName", System.Type.GetType("System.String"));
            dtbl.Columns.Add("ConsignorID", System.Type.GetType("System.String"));
            dtbl.Columns.Add("EntryDate", System.Type.GetType("System.String"));
            dtbl.Columns.Add("TypeLabel", System.Type.GetType("System.String"));
            dtbl.Columns.Add("Reference", System.Type.GetType("System.String"));
            dtbl.Columns.Add("Description", System.Type.GetType("System.String"));
            dtbl.Columns.Add("SaleAmount", typeof(double));
            dtbl.Columns.Add("RentAmount", typeof(double));
            dtbl.Columns.Add("PayoutAmount", typeof(double));
            dtbl.Columns.Add("Balance", typeof(double));
            dtbl.Columns.Add("ClosingBalance", typeof(double));

            string signed = " SUM(CASE cl.EntryType WHEN 'S' THEN cl.Amount WHEN 'P' THEN -cl.Amount WHEN 'R' THEN -cl.Amount ELSE 0 END) ";
            string cidFilter = consignId > 0 ? " and cl.ConsignorID = @CID " : "";
            string strSQLComm = " select u.CID, c.ConsignorID as ConsignorCode, c.Name as ConsignorName, u.EntryDate, u.EntryType, "
                              + " u.InvoiceNo, u.SKU, u.ItemDesc, u.Notes, u.TenderName, u.Amt "
                              + " from ( "
                              + "   select cl.ConsignorID as CID, @From as EntryDate, 0 as SortGrp, 0 as SortID, 'O' as EntryType, "
                              + "   CAST(NULL as int) as InvoiceNo, CAST(N'' as nvarchar(50)) as SKU, CAST(N'' as nvarchar(250)) as ItemDesc, "
                              + "   CAST(N'' as nvarchar(250)) as Notes, CAST(N'' as nvarchar(50)) as TenderName, " + signed + " as Amt "
                              + "   from ConsignorLedger cl where cl.CreatedOn < @From " + cidFilter
                              + "   group by cl.ConsignorID having ABS(" + signed + ") > 0.0000001 "
                              + "   union all "
                              + "   select cl.ConsignorID, cl.CreatedOn, 1, cl.ID, cl.EntryType, cl.InvoiceNo, "
                              + "   CAST(ISNULL(i.SKU,N'') as nvarchar(50)), CAST(ISNULL(i.Description,N'') as nvarchar(250)), "
                              + "   CAST(ISNULL(cl.Notes,N'') as nvarchar(250)), CAST(ISNULL(cl.TenderName,N'') as nvarchar(50)), cl.Amount "
                              + "   from ConsignorLedger cl left join Item i on i.ID = cl.ItemID "
                              + "   where cl.CreatedOn >= @From and cl.CreatedOn < @ToEx " + cidFilter
                              + " ) u inner join Consignor c on c.ID = u.CID "
                              + " order by c.Name, c.ID, u.SortGrp, u.EntryDate, u.SortID ";

            SqlCommand objSQlComm = new SqlCommand(strSQLComm, sqlConn);
            objSQlComm.Parameters.Add(new SqlParameter("@From", System.Data.SqlDbType.DateTime)).Value = from.Date;
            objSQlComm.Parameters.Add(new SqlParameter("@ToEx", System.Data.SqlDbType.DateTime)).Value = to.Date.AddDays(1);
            if (consignId > 0)
                objSQlComm.Parameters.Add(new SqlParameter("@CID", System.Data.SqlDbType.Int)).Value = consignId;
            SqlDataReader objSQLReader = null;

            try
            {
                if (sqlConn.State == System.Data.ConnectionState.Closed) { sqlConn.Open(); }
                objSQLReader = objSQlComm.ExecuteReader();

                string currentKey = null;
                double running = 0;
                int groupStart = 0;

                while (objSQLReader.Read())
                {
                    string key = objSQLReader["CID"].ToString();
                    if (key != currentKey)
                    {
                        SetClosingBalance(dtbl, groupStart, running);
                        groupStart = dtbl.Rows.Count;
                        currentKey = key;
                        running = 0;
                    }

                    string type = objSQLReader["EntryType"].ToString().Trim();
                    double amt = Functions.fnDouble(objSQLReader["Amt"].ToString());
                    running += LedgerSignedAmount(type, amt);

                    string reference = "";
                    int invNo = objSQLReader["InvoiceNo"] == DBNull.Value ? 0 : Functions.fnInt32(objSQLReader["InvoiceNo"].ToString());
                    if (invNo > 0) reference = "Inv " + invNo.ToString();

                    string desc = "";
                    string[] parts = { objSQLReader["SKU"].ToString().Trim(), objSQLReader["ItemDesc"].ToString().Trim(),
                                       objSQLReader["TenderName"].ToString().Trim(), objSQLReader["Notes"].ToString().Trim() };
                    foreach (string part in parts)
                    {
                        if (part == "") continue;
                        desc = desc == "" ? part : desc + " - " + part;
                    }

                    DateTime entryDate;
                    string entryDateText = "";
                    if (type != "O" && TryReadDate(objSQLReader["EntryDate"], out entryDate))
                        entryDateText = entryDate.ToString("d");
                    dtbl.Rows.Add(new object[] {
                        key,
                        objSQLReader["ConsignorName"].ToString(),
                        objSQLReader["ConsignorCode"].ToString(),
                        entryDateText,
                        LedgerTypeLabel(type),
                        reference,
                        type == "O" ? "Balance brought forward" : desc,
                        type == "S" ? amt : 0d,
                        (type == "R" || type == "C") ? amt : 0d,
                        type == "P" ? amt : 0d,
                        running,
                        0d });
                }
                SetClosingBalance(dtbl, groupStart, running);

                objSQLReader.Close();
                objSQLReader.Dispose();
                objSQlComm.Dispose();
                sqlConn.Close();
                return dtbl;
            }
            catch
            {
                if (objSQLReader != null) { objSQLReader.Close(); objSQLReader.Dispose(); }
                objSQlComm.Dispose();
                sqlConn.Close();
                return null;
            }
        }

        private static void SetClosingBalance(DataTable dtbl, int startRow, double closing)
        {
            for (int i = startRow; i < dtbl.Rows.Count; i++)
                dtbl.Rows[i]["ClosingBalance"] = closing;
        }

        /// <summary>
        /// Rent payments report: ledger R (deducted from balance) and C (cash) in the date range,
        /// with consignor/space details and Method. Filter by CreatedOn. consignId = 0 = all.
        /// </summary>
        public DataTable FetchConsignorRentPaymentsData(int consignId, DateTime from, DateTime to)
        {
            DataTable dtbl = new DataTable();
            string cidFilter = consignId > 0 ? " and cl.ConsignorID = @CID " : "";
            string strSQLComm = " select CAST(c.ID as nvarchar(20)) as ConsignorKey, "
                              + " c.ConsignorID as ConsignorCode, c.Name as ConsignorName, "
                              + " cl.CreatedOn as PostedOn, cl.DueDate, cl.Amount, "
                              + " cl.EntryType, "
                              + " CASE cl.EntryType WHEN 'C' THEN N'Pay Now' ELSE N'Balance' END as Method, "
                              + " CAST(ISNULL(cl.Notes,N'') as nvarchar(250)) as Notes, "
                              + " ISNULL(cl.RentalID,0) as RentalID, "
                              + " ISNULL(s.SpaceCode,N'') as SpaceCode, ISNULL(s.SpaceName,N'') as SpaceName, "
                              + " CASE WHEN ISNULL(s.SpaceCode,N'') = N'' THEN N'' "
                              + "      ELSE ISNULL(s.SpaceCode,N'') + N' - ' + ISNULL(s.SpaceName,N'') END as SpaceDisplay "
                              + " from ConsignorLedger cl "
                              + " inner join Consignor c on c.ID = cl.ConsignorID "
                              + " left join ConsignorSpaceRental r on r.ID = cl.RentalID "
                              + " left join RetailSpace s on s.ID = r.RetailSpaceID "
                              + " where cl.EntryType in ('R','C') "
                              + " and cl.CreatedOn >= @From and cl.CreatedOn < @ToEx " + cidFilter
                              + " order by c.Name, c.ID, cl.DueDate, cl.CreatedOn, cl.ID ";

            SqlCommand objSQlComm = new SqlCommand(strSQLComm, sqlConn);
            objSQlComm.Parameters.Add(new SqlParameter("@From", System.Data.SqlDbType.DateTime)).Value = from.Date;
            objSQlComm.Parameters.Add(new SqlParameter("@ToEx", System.Data.SqlDbType.DateTime)).Value = to.Date.AddDays(1);
            if (consignId > 0)
                objSQlComm.Parameters.Add(new SqlParameter("@CID", System.Data.SqlDbType.Int)).Value = consignId;
            SqlDataReader objSQLReader = null;
            try
            {
                if (sqlConn.State == System.Data.ConnectionState.Closed) { sqlConn.Open(); }
                objSQLReader = objSQlComm.ExecuteReader();
                dtbl.Load(objSQLReader);
                objSQLReader.Close();
                objSQLReader.Dispose();
                objSQlComm.Dispose();
                sqlConn.Close();
                return dtbl;
            }
            catch
            {
                if (objSQLReader != null) { objSQLReader.Close(); objSQLReader.Dispose(); }
                objSQlComm.Dispose();
                sqlConn.Close();
                return null;
            }
        }

        #endregion

        #region Retail spaces

        /// <summary>Shop spaces. activeOnly = true returns only IsActive='Y' spaces.</summary>
        public DataTable FetchRetailSpaces(bool activeOnly)
        {
            return FetchRetailSpaces(activeOnly, false);
        }

        /// <summary>
        /// Shop spaces. activeOnly = only IsActive='Y' spaces; availableOnly = only spaces without an active rental.
        /// </summary>
        public DataTable FetchRetailSpaces(bool activeOnly, bool availableOnly)
        {
            DataTable dtbl = new DataTable();
            string where = "";
            if (activeOnly) where = " where IsActive = 'Y' ";
            if (availableOnly)
                where += (where == "" ? " where " : " and ")
                       + " ID not in (select RetailSpaceID from ConsignorSpaceRental where Status = 'A') ";
            string strSQLComm = " select ID, SpaceCode, SpaceName, SpaceType, LocationNotes, DefaultMonthlyRent, IsActive, "
                              + " SpaceCode + N' - ' + SpaceName as SpaceDisplay "
                              + " from RetailSpace " + where
                              + " order by SpaceCode ";
            SqlCommand objSQlComm = new SqlCommand(strSQLComm, sqlConn);
            SqlDataReader objSQLReader = null;
            try
            {
                if (sqlConn.State == System.Data.ConnectionState.Closed) { sqlConn.Open(); }
                objSQLReader = objSQlComm.ExecuteReader();
                dtbl.Load(objSQLReader);
                objSQLReader.Close();
                objSQLReader.Dispose();
                objSQlComm.Dispose();
                sqlConn.Close();
                return dtbl;
            }
            catch
            {
                if (objSQLReader != null) { objSQLReader.Close(); objSQLReader.Dispose(); }
                objSQlComm.Dispose();
                sqlConn.Close();
                return dtbl;
            }
        }

        /// <summary>Insert (spaceId = 0) or update a shop space. Returns "" on success, otherwise an error message.</summary>
        public string InsertUpdateRetailSpace(int spaceId, string spaceCode, string spaceName, string spaceType,
            string locationNotes, double defaultMonthlyRent, bool isActive, out int newId)
        {
            newId = spaceId;
            spaceCode = (spaceCode ?? "").Trim();
            spaceName = (spaceName ?? "").Trim();
            if (spaceCode == "") return "Enter Space Code.";
            if (spaceName == "") return "Enter Space Name.";

            string strSQLComm = spaceId <= 0
                ? " insert into RetailSpace (SpaceCode,SpaceName,SpaceType,LocationNotes,DefaultMonthlyRent,IsActive,CreatedBy,CreatedOn,LastChangedBy,LastChangedOn) "
                  + " values (@SpaceCode,@SpaceName,@SpaceType,@LocationNotes,@DefaultMonthlyRent,@IsActive,@User,GETDATE(),@User,GETDATE()) "
                  + " select @@IDENTITY as ID "
                : " update RetailSpace set SpaceCode=@SpaceCode,SpaceName=@SpaceName,SpaceType=@SpaceType,LocationNotes=@LocationNotes, "
                  + " DefaultMonthlyRent=@DefaultMonthlyRent,IsActive=@IsActive,LastChangedBy=@User,LastChangedOn=GETDATE() where ID=@ID ";

            SqlCommand objSQlComm = null;
            SqlTransaction objSQLTran = null;
            try
            {
                objSQlComm = new SqlCommand(strSQLComm, Connection);
                if (sqlConn.State == System.Data.ConnectionState.Closed) { sqlConn.Open(); }
                objSQLTran = Connection.BeginTransaction();
                objSQlComm.Transaction = objSQLTran;

                objSQlComm.Parameters.Add(new SqlParameter("@SpaceCode", System.Data.SqlDbType.NVarChar)).Value = spaceCode;
                objSQlComm.Parameters.Add(new SqlParameter("@SpaceName", System.Data.SqlDbType.NVarChar)).Value = spaceName;
                objSQlComm.Parameters.Add(new SqlParameter("@SpaceType", System.Data.SqlDbType.NVarChar)).Value = string.IsNullOrEmpty(spaceType) ? (object)DBNull.Value : spaceType;
                objSQlComm.Parameters.Add(new SqlParameter("@LocationNotes", System.Data.SqlDbType.NVarChar)).Value = string.IsNullOrEmpty(locationNotes) ? (object)DBNull.Value : locationNotes;
                objSQlComm.Parameters.Add(new SqlParameter("@DefaultMonthlyRent", System.Data.SqlDbType.Float)).Value = defaultMonthlyRent < 0 ? 0 : defaultMonthlyRent;
                objSQlComm.Parameters.Add(new SqlParameter("@IsActive", System.Data.SqlDbType.Char)).Value = isActive ? "Y" : "N";
                objSQlComm.Parameters.Add(new SqlParameter("@User", System.Data.SqlDbType.Int)).Value = intLoginUserID > 0 ? intLoginUserID : 1;
                if (spaceId > 0)
                {
                    objSQlComm.Parameters.Add(new SqlParameter("@ID", System.Data.SqlDbType.Int)).Value = spaceId;
                    objSQlComm.ExecuteNonQuery();
                }
                else
                {
                    SqlDataReader rdr = objSQlComm.ExecuteReader();
                    if (rdr.Read()) newId = Functions.fnInt32(rdr["ID"].ToString());
                    rdr.Close();
                    rdr.Dispose();
                }

                objSQLTran.Commit();
                objSQLTran.Dispose();
                objSQlComm.Dispose();
                sqlConn.Close();
                return "";
            }
            catch (SqlException ex)
            {
                if (objSQLTran != null) { objSQLTran.Rollback(); objSQLTran.Dispose(); }
                if (objSQlComm != null) objSQlComm.Dispose();
                if (sqlConn != null) sqlConn.Close();
                if (ex.Number == 2627 || ex.Number == 2601) return "Space Code already exists.";
                return ex.Message;
            }
        }

        #endregion

        #region Space rentals

        /// <summary>Billing period codes: D = daily, W = weekly, M = monthly, Q = quarterly, Y = yearly.</summary>
        public static string BillingPeriodName(string period)
        {
            switch ((period ?? "").Trim().ToUpper())
            {
                case "D": return "Daily";
                case "W": return "Weekly";
                case "Q": return "Quarterly";
                case "Y": return "Yearly";
                default: return "Monthly";
            }
        }

        /// <summary>
        /// Next due date after <paramref name="due"/> for the billing period. Month based periods stay anchored
        /// to the rental start day (e.g. start on the 31st keeps clamping to month end instead of drifting).
        /// </summary>
        public static DateTime AdvanceDueDate(DateTime startDate, DateTime due, string period)
        {
            period = (period ?? "M").Trim().ToUpper();
            if (period == "D") return due.AddDays(1);
            if (period == "W") return due.AddDays(7);

            int step = period == "Y" ? 12 : (period == "Q" ? 3 : 1);
            int elapsed = (due.Year - startDate.Year) * 12 + (due.Month - startDate.Month);
            if (elapsed < 0) elapsed = 0;
            return startDate.Date.AddMonths(elapsed + step);
        }

        /// <summary>Rentals (space allocations) of a consignor with space details and display labels.</summary>
        public DataTable FetchRentalsForConsignor(int consignId)
        {
            DataTable dtbl = new DataTable();
            string strSQLComm = " select R.ID, R.ConsignorID, R.RetailSpaceID, S.SpaceCode, S.SpaceName, "
                              + " S.SpaceCode + N' - ' + S.SpaceName as SpaceDisplay, ISNULL(S.SpaceType,N'') as SpaceType, "
                              + " R.RentAmount, R.BillingPeriod, "
                              + " CASE R.BillingPeriod WHEN 'D' THEN N'Daily' WHEN 'W' THEN N'Weekly' WHEN 'Q' THEN N'Quarterly' "
                              + "   WHEN 'Y' THEN N'Yearly' ELSE N'Monthly' END as BillingPeriodDisplay, "
                              + " R.StartDate, R.EndDate, R.NextDueDate, R.Status, "
                              + " CASE R.Status WHEN 'A' THEN N'Active' WHEN 'E' THEN N'Ended' WHEN 'S' THEN N'Suspended' ELSE R.Status END as StatusDisplay, "
                              + " ISNULL(R.Notes,N'') as Notes "
                              + " from ConsignorSpaceRental R inner join RetailSpace S on S.ID = R.RetailSpaceID "
                              + " where R.ConsignorID = @CID "
                              + " order by CASE R.Status WHEN 'A' THEN 0 WHEN 'S' THEN 1 ELSE 2 END, R.StartDate desc, R.ID desc ";
            SqlCommand objSQlComm = new SqlCommand(strSQLComm, sqlConn);
            objSQlComm.Parameters.Add(new SqlParameter("@CID", System.Data.SqlDbType.Int)).Value = consignId;
            SqlDataReader objSQLReader = null;
            try
            {
                if (sqlConn.State == System.Data.ConnectionState.Closed) { sqlConn.Open(); }
                objSQLReader = objSQlComm.ExecuteReader();
                dtbl.Load(objSQLReader);
                objSQLReader.Close();
                objSQLReader.Dispose();
                objSQlComm.Dispose();
                sqlConn.Close();
                return dtbl;
            }
            catch
            {
                if (objSQLReader != null) { objSQLReader.Close(); objSQLReader.Dispose(); }
                objSQlComm.Dispose();
                sqlConn.Close();
                return dtbl;
            }
        }

        /// <summary>
        /// Insert (rentalId = 0) or update a space rental. When nextDueDate is null on insert, the first charge is due on startDate.
        /// A space can only have one active rental. Returns "" on success, otherwise an error message.
        /// </summary>
        public string SaveRental(int rentalId, int consignId, int retailSpaceId, double rentAmount, string billingPeriod,
            DateTime startDate, DateTime? endDate, DateTime? nextDueDate, string status, string notes, out int newId)
        {
            newId = rentalId;
            if (consignId <= 0) return "Select a consignor.";
            if (retailSpaceId <= 0) return "Select a space.";
            if (rentAmount < 0) return "Rent amount cannot be negative.";
            billingPeriod = (billingPeriod ?? "M").Trim().ToUpper();
            if ("DWMQY".IndexOf(billingPeriod) < 0 || billingPeriod.Length != 1) billingPeriod = "M";
            status = (status ?? "A").Trim().ToUpper();
            if (status != "A" && status != "E" && status != "S") status = "A";
            if (endDate.HasValue && endDate.Value.Date < startDate.Date) return "End Date cannot be before Start Date.";
            if (!nextDueDate.HasValue && rentalId <= 0) nextDueDate = startDate.Date;

            SqlCommand objSQlComm = null;
            SqlTransaction objSQLTran = null;
            try
            {
                if (sqlConn.State == System.Data.ConnectionState.Closed) { sqlConn.Open(); }
                objSQLTran = Connection.BeginTransaction();

                if (status == "A")
                {
                    objSQlComm = new SqlCommand(" select COUNT(*) from ConsignorSpaceRental where RetailSpaceID=@SID and Status='A' and ID <> @ID ", Connection, objSQLTran);
                    objSQlComm.Parameters.Add(new SqlParameter("@SID", System.Data.SqlDbType.Int)).Value = retailSpaceId;
                    objSQlComm.Parameters.Add(new SqlParameter("@ID", System.Data.SqlDbType.Int)).Value = rentalId;
                    int taken = Functions.fnInt32(objSQlComm.ExecuteScalar().ToString());
                    objSQlComm.Dispose();
                    objSQlComm = null;
                    if (taken > 0)
                    {
                        objSQLTran.Rollback();
                        objSQLTran.Dispose();
                        sqlConn.Close();
                        return "This space is already assigned to another active rental.";
                    }
                }

                string strSQLComm = rentalId <= 0
                    ? " insert into ConsignorSpaceRental (ConsignorID,RetailSpaceID,RentAmount,BillingPeriod,StartDate,EndDate,NextDueDate,Status,Notes,CreatedBy,CreatedOn,LastChangedBy,LastChangedOn) "
                      + " values (@ConsignorID,@RetailSpaceID,@RentAmount,@BillingPeriod,@StartDate,@EndDate,@NextDueDate,@Status,@Notes,@User,GETDATE(),@User,GETDATE()) "
                      + " select @@IDENTITY as ID "
                    : " update ConsignorSpaceRental set RetailSpaceID=@RetailSpaceID,RentAmount=@RentAmount,BillingPeriod=@BillingPeriod, "
                      + " StartDate=@StartDate,EndDate=@EndDate,NextDueDate=@NextDueDate,Status=@Status,Notes=@Notes, "
                      + " LastChangedBy=@User,LastChangedOn=GETDATE() where ID=@ID and ConsignorID=@ConsignorID ";

                objSQlComm = new SqlCommand(strSQLComm, Connection, objSQLTran);
                objSQlComm.Parameters.Add(new SqlParameter("@ConsignorID", System.Data.SqlDbType.Int)).Value = consignId;
                objSQlComm.Parameters.Add(new SqlParameter("@RetailSpaceID", System.Data.SqlDbType.Int)).Value = retailSpaceId;
                objSQlComm.Parameters.Add(new SqlParameter("@RentAmount", System.Data.SqlDbType.Float)).Value = rentAmount;
                objSQlComm.Parameters.Add(new SqlParameter("@BillingPeriod", System.Data.SqlDbType.Char)).Value = billingPeriod;
                objSQlComm.Parameters.Add(new SqlParameter("@StartDate", System.Data.SqlDbType.DateTime)).Value = startDate.Date;
                objSQlComm.Parameters.Add(new SqlParameter("@EndDate", System.Data.SqlDbType.DateTime)).Value = endDate.HasValue ? (object)endDate.Value.Date : DBNull.Value;
                objSQlComm.Parameters.Add(new SqlParameter("@NextDueDate", System.Data.SqlDbType.DateTime)).Value = nextDueDate.HasValue ? (object)nextDueDate.Value.Date : DBNull.Value;
                objSQlComm.Parameters.Add(new SqlParameter("@Status", System.Data.SqlDbType.Char)).Value = status;
                objSQlComm.Parameters.Add(new SqlParameter("@Notes", System.Data.SqlDbType.NVarChar)).Value = string.IsNullOrEmpty(notes) ? (object)DBNull.Value : notes;
                objSQlComm.Parameters.Add(new SqlParameter("@User", System.Data.SqlDbType.Int)).Value = intLoginUserID > 0 ? intLoginUserID : 1;
                if (rentalId > 0)
                {
                    objSQlComm.Parameters.Add(new SqlParameter("@ID", System.Data.SqlDbType.Int)).Value = rentalId;
                    objSQlComm.ExecuteNonQuery();
                }
                else
                {
                    SqlDataReader rdr = objSQlComm.ExecuteReader();
                    if (rdr.Read()) newId = Functions.fnInt32(rdr["ID"].ToString());
                    rdr.Close();
                    rdr.Dispose();
                }

                objSQLTran.Commit();
                objSQLTran.Dispose();
                objSQlComm.Dispose();
                sqlConn.Close();
                return "";
            }
            catch (SqlException ex)
            {
                if (objSQLTran != null) { objSQLTran.Rollback(); objSQLTran.Dispose(); }
                if (objSQlComm != null) objSQlComm.Dispose();
                if (sqlConn != null) sqlConn.Close();
                return ex.Message;
            }
        }

        /// <summary>End a rental: Status = E, EndDate = endDate and no further due date. History and posted charges are kept.</summary>
        public string EndRental(int rentalId, DateTime endDate)
        {
            if (rentalId <= 0) return "";
            SqlCommand objSQlComm = null;
            try
            {
                objSQlComm = new SqlCommand(" update ConsignorSpaceRental set Status='E', EndDate=@EndDate, NextDueDate=NULL, "
                                          + " LastChangedBy=@User, LastChangedOn=GETDATE() where ID=@ID ", sqlConn);
                objSQlComm.Parameters.Add(new SqlParameter("@EndDate", System.Data.SqlDbType.DateTime)).Value = endDate.Date;
                objSQlComm.Parameters.Add(new SqlParameter("@User", System.Data.SqlDbType.Int)).Value = intLoginUserID > 0 ? intLoginUserID : 1;
                objSQlComm.Parameters.Add(new SqlParameter("@ID", System.Data.SqlDbType.Int)).Value = rentalId;
                if (sqlConn.State == System.Data.ConnectionState.Closed) { sqlConn.Open(); }
                objSQlComm.ExecuteNonQuery();
                objSQlComm.Dispose();
                sqlConn.Close();
                return "";
            }
            catch (SqlException ex)
            {
                if (objSQlComm != null) objSQlComm.Dispose();
                if (sqlConn != null) sqlConn.Close();
                return ex.Message;
            }
        }

        /// <summary>
        /// Delete a space assignment (ConsignorSpaceRental). Ledger rent rows are kept; RentalID is cleared.
        /// When no other assignments reference the RetailSpace, that catalog space is deleted too
        /// so it no longer appears in Assign Space.
        /// </summary>
        public string DeleteRental(int rentalId)
        {
            if (rentalId <= 0) return "Select a space assignment to delete.";
            SqlCommand objSQlComm = null;
            SqlTransaction objSQLTran = null;
            try
            {
                if (sqlConn.State == System.Data.ConnectionState.Closed) { sqlConn.Open(); }
                objSQLTran = sqlConn.BeginTransaction();

                int retailSpaceId = 0;
                objSQlComm = new SqlCommand(
                    " select ISNULL(RetailSpaceID,0) from ConsignorSpaceRental where ID = @ID ", sqlConn, objSQLTran);
                objSQlComm.Parameters.Add(new SqlParameter("@ID", System.Data.SqlDbType.Int)).Value = rentalId;
                object spaceVal = objSQlComm.ExecuteScalar();
                if (spaceVal != null && spaceVal != DBNull.Value)
                    retailSpaceId = Functions.fnInt32(spaceVal.ToString());
                objSQlComm.Dispose();
                objSQlComm = null;

                objSQlComm = new SqlCommand(
                    " update ConsignorLedger set RentalID = NULL where RentalID = @ID ", sqlConn, objSQLTran);
                objSQlComm.Parameters.Add(new SqlParameter("@ID", System.Data.SqlDbType.Int)).Value = rentalId;
                objSQlComm.ExecuteNonQuery();
                objSQlComm.Dispose();
                objSQlComm = null;

                objSQlComm = new SqlCommand(
                    " delete from ConsignorSpaceRental where ID = @ID ", sqlConn, objSQLTran);
                objSQlComm.Parameters.Add(new SqlParameter("@ID", System.Data.SqlDbType.Int)).Value = rentalId;
                int rows = objSQlComm.ExecuteNonQuery();
                objSQlComm.Dispose();
                objSQlComm = null;

                // Remove catalog space when nothing else uses it (keeps Assign Space list clean)
                if (retailSpaceId > 0)
                {
                    objSQlComm = new SqlCommand(
                        " if not exists (select 1 from ConsignorSpaceRental where RetailSpaceID = @SID) "
                        + " delete from RetailSpace where ID = @SID ", sqlConn, objSQLTran);
                    objSQlComm.Parameters.Add(new SqlParameter("@SID", System.Data.SqlDbType.Int)).Value = retailSpaceId;
                    objSQlComm.ExecuteNonQuery();
                    objSQlComm.Dispose();
                    objSQlComm = null;
                }

                objSQLTran.Commit();
                objSQLTran.Dispose();
                objSQLTran = null;
                sqlConn.Close();
                return rows > 0 ? "" : "Space assignment was not found.";
            }
            catch (SqlException ex)
            {
                if (objSQlComm != null) { try { objSQlComm.Dispose(); } catch { } }
                if (objSQLTran != null)
                {
                    try { objSQLTran.Rollback(); } catch { }
                    try { objSQLTran.Dispose(); } catch { }
                }
                if (sqlConn != null && sqlConn.State == System.Data.ConnectionState.Open) sqlConn.Close();
                return ex.Message;
            }
        }

        private static void InsertRentLedgerOnCommand(SqlConnection conn, SqlTransaction tran, int consignId, int rentalId,
            double amount, DateTime dueDate, string notes, int createdBy)
        {
            SqlCommand cmd = new SqlCommand(
                " insert into ConsignorLedger (ConsignorID,EntryType,Amount,Notes,CreatedBy,CreatedOn,RentalID,DueDate) "
                + " values (@ConsignorID,'R',@Amount,@Notes,@CreatedBy,GETDATE(),@RentalID,@DueDate) ", conn, tran);
            cmd.Parameters.Add(new SqlParameter("@ConsignorID", System.Data.SqlDbType.Int)).Value = consignId;
            cmd.Parameters.Add(new SqlParameter("@Amount", System.Data.SqlDbType.Float)).Value = amount;
            cmd.Parameters.Add(new SqlParameter("@Notes", System.Data.SqlDbType.NVarChar)).Value = string.IsNullOrEmpty(notes) ? (object)DBNull.Value : notes;
            cmd.Parameters.Add(new SqlParameter("@CreatedBy", System.Data.SqlDbType.Int)).Value = createdBy > 0 ? (object)createdBy : DBNull.Value;
            cmd.Parameters.Add(new SqlParameter("@RentalID", System.Data.SqlDbType.Int)).Value = rentalId;
            cmd.Parameters.Add(new SqlParameter("@DueDate", System.Data.SqlDbType.DateTime)).Value = dueDate.Date;
            cmd.ExecuteNonQuery();
            cmd.Dispose();
        }

        /// <summary>
        /// Post a one-off rent charge (ledger EntryType 'R') for a rental. The charge reduces the open balance
        /// owed to the consignor. Does not change the rental's NextDueDate.
        /// </summary>
        public string PostRentalCharge(int rentalId, double amount, DateTime dueDate, string notes)
        {
            if (rentalId <= 0) return "Select a rental.";
            if (amount <= 0) return "Enter a rent amount greater than zero.";

            SqlCommand objSQlComm = null;
            SqlTransaction objSQLTran = null;
            SqlDataReader rdr = null;
            try
            {
                if (sqlConn.State == System.Data.ConnectionState.Closed) { sqlConn.Open(); }
                objSQLTran = Connection.BeginTransaction();

                objSQlComm = new SqlCommand(" select R.ConsignorID, S.SpaceCode, S.SpaceName from ConsignorSpaceRental R "
                                          + " inner join RetailSpace S on S.ID = R.RetailSpaceID where R.ID = @ID ", Connection, objSQLTran);
                objSQlComm.Parameters.Add(new SqlParameter("@ID", System.Data.SqlDbType.Int)).Value = rentalId;
                int consignId = 0;
                string spaceText = "";
                rdr = objSQlComm.ExecuteReader();
                if (rdr.Read())
                {
                    consignId = Functions.fnInt32(rdr["ConsignorID"].ToString());
                    spaceText = rdr["SpaceCode"].ToString() + " " + rdr["SpaceName"].ToString();
                }
                rdr.Close();
                rdr.Dispose();
                rdr = null;
                objSQlComm.Dispose();
                objSQlComm = null;

                if (consignId <= 0)
                {
                    objSQLTran.Rollback();
                    objSQLTran.Dispose();
                    sqlConn.Close();
                    return "Rental not found.";
                }

                string text = "Rent - " + spaceText.Trim() + " (due " + dueDate.ToString("d") + ")";
                if (!string.IsNullOrWhiteSpace(notes)) text += " " + notes.Trim();
                if (text.Length > 250) text = text.Substring(0, 250);
                InsertRentLedgerOnCommand(Connection, objSQLTran, consignId, rentalId, amount, dueDate, text, intLoginUserID);

                objSQLTran.Commit();
                objSQLTran.Dispose();
                sqlConn.Close();
                return "";
            }
            catch (SqlException ex)
            {
                if (rdr != null) { rdr.Close(); rdr.Dispose(); }
                if (objSQlComm != null) objSQlComm.Dispose();
                if (objSQLTran != null) { objSQLTran.Rollback(); objSQLTran.Dispose(); }
                if (sqlConn != null) sqlConn.Close();
                return ex.Message;
            }
        }

        /// <summary>Post rent due on or before asOfDate for all consignors.</summary>
        public string PostDueRentals(DateTime asOfDate)
        {
            int count;
            double total;
            return PostDueRentals(asOfDate, 0, out count, out total);
        }

        /// <summary>
        /// For every active rental with NextDueDate &lt;= asOfDate (consignId = 0 for all consignors) post one 'R' ledger
        /// charge per elapsed billing period and advance NextDueDate. A rental whose next due date passes its EndDate is ended.
        /// Each rental is processed in its own transaction, so repeating the call never double-charges a period.
        /// </summary>
        public string PostDueRentals(DateTime asOfDate, int consignId, out int postedCount, out double postedTotal)
        {
            postedCount = 0;
            postedTotal = 0;

            DataTable due = new DataTable();
            SqlCommand objSQlComm = null;
            SqlDataReader objSQLReader = null;
            try
            {
                if (sqlConn.State == System.Data.ConnectionState.Closed) { sqlConn.Open(); }
                objSQlComm = new SqlCommand(" select R.ID, R.ConsignorID, R.RentAmount, R.BillingPeriod, R.StartDate, R.EndDate, R.NextDueDate, "
                                          + " S.SpaceCode, S.SpaceName "
                                          + " from ConsignorSpaceRental R inner join RetailSpace S on S.ID = R.RetailSpaceID "
                                          + " where R.Status='A' and R.NextDueDate is not null and R.NextDueDate <= @AsOf and R.RentAmount > 0 "
                                          + (consignId > 0 ? " and R.ConsignorID = @CID " : "")
                                          + " order by R.ID ", sqlConn);
                objSQlComm.Parameters.Add(new SqlParameter("@AsOf", System.Data.SqlDbType.DateTime)).Value = asOfDate.Date;
                if (consignId > 0)
                    objSQlComm.Parameters.Add(new SqlParameter("@CID", System.Data.SqlDbType.Int)).Value = consignId;
                objSQLReader = objSQlComm.ExecuteReader();
                due.Load(objSQLReader);
                objSQLReader.Close();
                objSQLReader.Dispose();
                objSQLReader = null;
                objSQlComm.Dispose();
                objSQlComm = null;
            }
            catch (SqlException ex)
            {
                if (objSQLReader != null) { objSQLReader.Close(); objSQLReader.Dispose(); }
                if (objSQlComm != null) objSQlComm.Dispose();
                if (sqlConn != null) sqlConn.Close();
                return ex.Message;
            }

            foreach (DataRow dr in due.Rows)
            {
                int rentalId = Functions.fnInt32(dr["ID"].ToString());
                int cid = Functions.fnInt32(dr["ConsignorID"].ToString());
                double rent = Functions.fnDouble(dr["RentAmount"].ToString());
                string period = dr["BillingPeriod"].ToString();
                DateTime start;
                DateTime next;
                if (!TryReadDate(dr["StartDate"], out start)) continue;
                if (!TryReadDate(dr["NextDueDate"], out next)) continue;
                DateTime? end = null;
                DateTime endVal;
                if (TryReadDate(dr["EndDate"], out endVal)) end = endVal.Date;
                start = start.Date;
                next = next.Date;
                string spaceText = (dr["SpaceCode"].ToString() + " " + dr["SpaceName"].ToString()).Trim();

                SqlTransaction objSQLTran = null;
                try
                {
                    if (sqlConn.State == System.Data.ConnectionState.Closed) { sqlConn.Open(); }
                    objSQLTran = Connection.BeginTransaction();

                    int guard = 0;
                    int rowCount = 0;
                    double rowTotal = 0;
                    string status = "A";
                    while (next <= asOfDate.Date && guard++ < 1000)
                    {
                        if (end.HasValue && next > end.Value) { status = "E"; break; }
                        InsertRentLedgerOnCommand(Connection, objSQLTran, cid, rentalId, rent, next,
                            "Rent - " + spaceText + " (" + BillingPeriodName(period) + ", due " + next.ToString("d") + ")", intLoginUserID);
                        rowCount++;
                        rowTotal += rent;
                        next = AdvanceDueDate(start, next, period);
                    }
                    if (end.HasValue && next > end.Value) status = "E";

                    objSQlComm = new SqlCommand(" update ConsignorSpaceRental set NextDueDate=@Next, Status=@Status, "
                                              + " LastChangedBy=@User, LastChangedOn=GETDATE() where ID=@ID ", Connection, objSQLTran);
                    objSQlComm.Parameters.Add(new SqlParameter("@Next", System.Data.SqlDbType.DateTime)).Value = status == "E" ? DBNull.Value : (object)next;
                    objSQlComm.Parameters.Add(new SqlParameter("@Status", System.Data.SqlDbType.Char)).Value = status;
                    objSQlComm.Parameters.Add(new SqlParameter("@User", System.Data.SqlDbType.Int)).Value = intLoginUserID > 0 ? intLoginUserID : 1;
                    objSQlComm.Parameters.Add(new SqlParameter("@ID", System.Data.SqlDbType.Int)).Value = rentalId;
                    objSQlComm.ExecuteNonQuery();
                    objSQlComm.Dispose();
                    objSQlComm = null;

                    objSQLTran.Commit();
                    objSQLTran.Dispose();
                    sqlConn.Close();

                    postedCount += rowCount;
                    postedTotal += rowTotal;
                }
                catch (SqlException ex)
                {
                    if (objSQlComm != null) objSQlComm.Dispose();
                    if (objSQLTran != null) { objSQLTran.Rollback(); objSQLTran.Dispose(); }
                    if (sqlConn != null) sqlConn.Close();
                    return ex.Message;
                }
            }

            due.Dispose();
            return "";
        }

        #endregion
    }
}
