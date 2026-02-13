using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using WebApi.Models;

namespace WebApi
{
    public class DL_LOGIN : DCommon
    {
        DBManager oDbm;
        DCommon oDlcom = null;
        PCommon oPlcom = null;

        public DL_LOGIN()
        {
            oDbm = SqlDBProvider();
            oDlcom = new DCommon();
            oPlcom = new PCommon();
        }
        public string DtToString(DataTable dt)
        {
            string sRow = string.Empty;
            string sDTString = string.Empty;
            if (dt.Rows.Count != 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string sCol = string.Empty;
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        sCol = sCol + dt.Rows[i][j].ToString() + "$";
                    }
                    sRow = sRow + sCol.Substring(0, sCol.Length - 1) + "#";
                }
                sDTString = sRow.Substring(0, sRow.Length - 1);
            }
            return sDTString;
        }
        public static string sValid = "VALID";
        public static string sInValid = "INVALID";

        public string UserLogin(string _sLoginID, string _sPassword,string dbType)
        {
            DataTable DT = new DataTable();
            string _strRersult = string.Empty;
            try
            {
                oDbm.Open();
                oDbm.CreateParameters(3);
                oDbm.AddParameters(0, "@Type", dbType);
                oDbm.AddParameters(1, "@UserID", _sLoginID);
                oDbm.AddParameters(2, "@Password", _sPassword);
               

                DT = oDbm.ExecuteDataSet(System.Data.CommandType.StoredProcedure, "PRC_UserSupplier_EndUser").Tables[0];

                if (DT.Rows.Count > 0)
                {
                    
                        for (int i = 0; i < DT.Rows.Count; i++)
                        {
                            _strRersult += Convert.ToString(DT.Rows[i]["SupplierCode"].ToString() + "|" + DT.Rows[i]["SupplierPlantCode"].ToString() + "|" + DT.Rows[i]["PackingStation"].ToString()
                                + "|" + DT.Rows[i]["UserID"].ToString() + "|" + DT.Rows[i]["USERNAME"].ToString() + "|" + DT.Rows[i]["PASSWORD"].ToString() + "|" + DT.Rows[i]["EmailId"].ToString()
                                + "|" + DT.Rows[i]["GroupID"].ToString() + "|" + DT.Rows[i]["GroupName"].ToString() + "|" + DT.Rows[i]["CreatedBy"].ToString() + "|" + DT.Rows[i]["CreatedOn"].ToString() + "|");
                        }
                        _strRersult = _strRersult.Trim('|');
                    
                    
                    // _strRersult = clsMsgRule.sValid + "~" + DtToString(DT);
                }
                else
                {
                    //_strRersult = clsMsgRule.sInValid + "~Invalid User Id or Password";
                    _strRersult = "INVALID USER ID OR PASSWORD";
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oDbm.Close();
            }
            return _strRersult;
        }

        public string UserChangePass(string _sLoginID, string _sPassword, string dbType,string NewPassword)
        {
            DataTable DT = new DataTable();
            string _strRersult = string.Empty;
            try
            {
                oDbm.Open();
                oDbm.CreateParameters(4);
                oDbm.AddParameters(0, "@Type", dbType);
                oDbm.AddParameters(1, "@UserID", _sLoginID);
                oDbm.AddParameters(2, "@Password", _sPassword);
                oDbm.AddParameters(3, "@NewPassword", NewPassword);

                DT = oDbm.ExecuteDataSet(System.Data.CommandType.StoredProcedure, "PRC_UserSupplier_EndUser").Tables[0];

                if (DT.Rows.Count > 0)
                {

                    _strRersult = DT.Rows[0]["RESULT"].ToString();
                    // _strRersult = clsMsgRule.sValid + "~" + DtToString(DT);
                }
                else
                {
                    //_strRersult = clsMsgRule.sInValid + "~Invalid User Id or Password";
                    _strRersult = "INVALID USER ID OR PASSWORD";
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oDbm.Close();
            }
            return _strRersult;
        }


        public string GetPrn(string _sLoginID, string SupplierCode, string dbType, string IP, string Port)
        {
            DataTable DT = new DataTable();
            string _strRersult = string.Empty;
            try
            {
                oDbm.Open();
                oDbm.CreateParameters(5);
                oDbm.AddParameters(0, "@Type", dbType);
                oDbm.AddParameters(1, "@UserID", _sLoginID);
                oDbm.AddParameters(2, "@SupplierCode", SupplierCode);
                oDbm.AddParameters(3, "@IP", IP);
                oDbm.AddParameters(4, "@Port", Port);
             
                DT = oDbm.ExecuteDataSet(System.Data.CommandType.StoredProcedure, "PRC_UserSupplier_EndUser").Tables[0];

                if (DT.Rows.Count > 0)
                {

                    _strRersult = DT.Rows[0]["RESULT"].ToString() + "Barcode" + DT.Rows[0]["Barcode"].ToString();
                    // _strRersult = clsMsgRule.sValid + "~" + DtToString(DT);
                }
                else
                {
                    //_strRersult = clsMsgRule.sInValid + "~Invalid User Id or Password";
                    _strRersult = "INVALID";
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oDbm.Close();
            }
            return _strRersult;
        }

        public string DeletePrn(string _sLoginID, string SupplierCode, string dbType, string IP,string Port,string Barcode)
        {
            DataTable DT = new DataTable();
            string _strRersult = string.Empty;
            try
            {
                oDbm.Open();
                oDbm.CreateParameters(6);
                oDbm.AddParameters(0, "@Type", dbType);
                oDbm.AddParameters(1, "@UserID", _sLoginID);
                oDbm.AddParameters(2, "@SupplierCode", SupplierCode);
                oDbm.AddParameters(3, "@IP", IP);
                oDbm.AddParameters(4, "@Port", Port);
                oDbm.AddParameters(5, "@Barcode", Barcode);

                DT = oDbm.ExecuteDataSet(System.Data.CommandType.StoredProcedure, "PRC_UserSupplier_EndUser").Tables[0];

                if (DT.Rows.Count > 0)
                {

                    _strRersult = DT.Rows[0]["RESULT"].ToString();
                    // _strRersult = clsMsgRule.sValid + "~" + DtToString(DT);
                }
                else
                {
                    //_strRersult = clsMsgRule.sInValid + "~Invalid User Id or Password";
                    _strRersult = "INVALID";
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oDbm.Close();
            }
            return _strRersult;
        }
        public string GetAppVersionHht(string dbType, string AppName)
        {
            DataTable DT = new DataTable();
            string _strRersult = string.Empty;
            try
            {
                oDbm.Open();
                oDbm.CreateParameters(2);
                oDbm.AddParameters(0, "@Type", dbType);
                oDbm.AddParameters(1, "@AppName", AppName);

                DT = oDbm.ExecuteDataSet(System.Data.CommandType.StoredProcedure, "PRC_UserSupplier_EndUser").Tables[0];

                if (DT.Rows.Count > 0)
                {

                    _strRersult = DT.Rows[0]["App_Version"].ToString();
                }
                else
                {
                    //_strRersult = clsMsgRule.sInValid + "~Invalid User Id or Password";
                    _strRersult = "No New Version";
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oDbm.Close();
            }
            return _strRersult;
        }

        public DataTable UserLoginPC(string dbType, string _sLoginID, string _sPassword,string NewPassword)
        {
            DataTable DT = new DataTable();
            string _strRersult = string.Empty;
            try
            {
                oDbm.Open();
                oDbm.CreateParameters(4);
                oDbm.AddParameters(0, "@Type", dbType);
                oDbm.AddParameters(1, "@UserID", _sLoginID);
                oDbm.AddParameters(2, "@Password", _sPassword);
                oDbm.AddParameters(3, "@NewPassword", NewPassword);
                DT = oDbm.ExecuteDataSet(System.Data.CommandType.StoredProcedure, "PRC_UserSupplier_EndUser").Tables[0];
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oDbm.Close();
            }
            return DT;
        }


        public DataTable GetAppVersion(string dbType, string AppName)
        {
            DataTable DT = new DataTable();
            string _strRersult = string.Empty;
            try
            {
                oDbm.Open();
                oDbm.CreateParameters(2);
                oDbm.AddParameters(0, "@Type", dbType);
                oDbm.AddParameters(1, "@AppName", AppName);
                DT = oDbm.ExecuteDataSet(System.Data.CommandType.StoredProcedure, "PRC_UserSupplier_EndUser").Tables[0];
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oDbm.Close();
            }
            return DT;
        }

        public DataTable AppDownloader(string dbType, string AppName)
        {
            DataTable DT = new DataTable();
            string _strRersult = string.Empty;
            try
            {
                oDbm.Open();
                oDbm.CreateParameters(2);
                oDbm.AddParameters(0, "@Type", dbType);
                oDbm.AddParameters(1, "@AppName", AppName);
                DT = oDbm.ExecuteDataSet(System.Data.CommandType.StoredProcedure, "PRC_UserSupplier_EndUser").Tables[0];
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oDbm.Close();
            }
            return DT;
        }
        public DataTable AppDownload(string dbType)
        {
            DataTable DT = new DataTable();
            string _strRersult = string.Empty;
            try
            {
                oDbm.Open();
                oDbm.CreateParameters(2);
                oDbm.AddParameters(0, "@Type", dbType);
                DT = oDbm.ExecuteDataSet(System.Data.CommandType.StoredProcedure, "PRC_UserSupplier_EndUser").Tables[0];
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oDbm.Close();
            }
            return DT;
        }
    }
}
