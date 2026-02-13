using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using WebApi.Models;

namespace WebApi
{
    public class DL_INBOUND : DCommon
    {
        DBManager oDbm;
        DCommon oDlcom = null;
        PCommon oPlcom = null;

        public DL_INBOUND()
        {
            oDbm = SqlDBProvider();
            oDlcom = new DCommon();
            oPlcom = new PCommon();
        }

        public string REOPEN(string _sTicketNo, string sComment,string sUserID)
        {
            DataTable DT = new DataTable();
            string _strRersult = string.Empty;
            try
            {
                oDbm.Open();
                oDbm.CreateParameters(4);
                oDbm.AddParameters(0, "@TYPE", "REOPEN");
                oDbm.AddParameters(1, "@USER_ID", sUserID);
                oDbm.AddParameters(2, "@TICKETNO", _sTicketNo);
                oDbm.AddParameters(3, "@COMMENT", sComment);

                DT = oDbm.ExecuteDataSet(System.Data.CommandType.StoredProcedure, "USP_PROCESS").Tables[0];

                if (DT.Rows.Count > 0) 
                {
                    _strRersult = Convert.ToString(DT.Rows[0][0].ToString());
                }

                else
                {
                    _strRersult = "Error in upload";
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

        public string UserLogin(string _sLoginID, string _sPassword)
        {
            DataTable DT = new DataTable();
            string _strRersult = string.Empty;
            try
            {
                oDbm.Open();
                oDbm.CreateParameters(3);
                oDbm.AddParameters(0, "@TYPE", "USER_LOGIN");
                oDbm.AddParameters(1, "@USER_ID", _sLoginID);
                oDbm.AddParameters(2, "@PASSWORD", _sPassword);

                DT = oDbm.ExecuteDataSet(System.Data.CommandType.StoredProcedure, "USP_PROCESS").Tables[0];

                if (DT.Rows.Count > 0) 
                {
                    _strRersult = Convert.ToString(DT.Rows[0][0].ToString());
                }

                else
                {
                    _strRersult = "Error in upload";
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

        public string CreateUser(string _sLoginID, string _sPassword, string sUserName, string emailId, string Phone,string depart)
        {
            DataTable DT = new DataTable();
            string _strRersult = string.Empty;
            try
            {

                oDbm.Open();
                oDbm.CreateParameters(7);
                oDbm.AddParameters(0, "@TYPE", "CREATE_USER");
                oDbm.AddParameters(1, "@USER_ID", _sLoginID);
                oDbm.AddParameters(2, "@PASSWORD", _sPassword);
                oDbm.AddParameters(3, "@USERNAME", sUserName);
                oDbm.AddParameters(4, "@EMAIL", emailId);
                oDbm.AddParameters(5, "@PHONE", Phone);
                oDbm.AddParameters(6, "@DEPARTMENT", depart);
                DT = oDbm.ExecuteDataSet(System.Data.CommandType.StoredProcedure, "USP_PROCESS").Tables[0];

                if (DT.Rows.Count > 0) 
                {
                    _strRersult = Convert.ToString(DT.Rows[0][0].ToString());
                }

                else
                {
                    _strRersult = "Error in upload";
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

        public string CreateTicket(string ticketNo, string serviceDep, string priority, string issue, string desc, string sUser)
        {
            DataTable DT = new DataTable();
            string _strRersult = string.Empty;
            try
            {
                string sRunningNo = GetRunningSerialNo();
                oDbm.Open();
                oDbm.CreateParameters(7);
                oDbm.AddParameters(0, "@TYPE", "GENRATE");
                oDbm.AddParameters(1, "@TICKETNO", "RES" + sRunningNo);
                oDbm.AddParameters(2, "@DEPARTMENT", serviceDep);
                oDbm.AddParameters(3, "@PRIORITY", priority);
                oDbm.AddParameters(4, "@ISSUE", issue);
                oDbm.AddParameters(5, "@DESCRIPTION", desc);
                oDbm.AddParameters(6, "@USER_ID", sUser);
                DT = oDbm.ExecuteDataSet(System.Data.CommandType.StoredProcedure, "USP_PROCESS").Tables[0];

                if (DT.Rows.Count > 0) 
                {
                    _strRersult = Convert.ToString(DT.Rows[0][0].ToString()) + "|" + sRunningNo;
                }

                else
                {
                    _strRersult = "Error in upload";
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

        public string GetRunningSerialNo()
        {
            DataTable DT = new DataTable();
            string _strRersult = string.Empty;
            try
            {
                oDbm.Open();
                oDbm.CreateParameters(1);
                oDbm.AddParameters(0, "@TrnType", "A");

                DT = oDbm.ExecuteDataSet(System.Data.CommandType.StoredProcedure, "USP_getRunningSerial").Tables[0];

                if (DT.Rows.Count > 0) 
                {
                    _strRersult = Convert.ToString(DT.Rows[0][0].ToString());
                }

                else
                {
                    _strRersult = "Error in upload";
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
        public string CloseTicket(string ticketNo, string SUserId,string sComment)
        {
            DataTable DT = new DataTable();
            string _strRersult = string.Empty;
            try
            {
                oDbm.Open();
                oDbm.CreateParameters(4);
                oDbm.AddParameters(0, "@TYPE", "CLOSE");
                oDbm.AddParameters(1, "@TICKETNO", ticketNo);
                oDbm.AddParameters(2, "@USER_ID", SUserId);
                oDbm.AddParameters(3, "@COMMENT", sComment);

                DT = oDbm.ExecuteDataSet(System.Data.CommandType.StoredProcedure, "USP_PROCESS").Tables[0];

                if (DT.Rows.Count > 0) 
                {
                    _strRersult = Convert.ToString(DT.Rows[0][0].ToString());
                }

                else
                {
                    _strRersult = "Error in upload";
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

        public List<string> BINDDEPARTMENT()
        {
            DataTable DT = new DataTable();
            List<string> _objList = null;
            try
            {
                oDbm.Open();
                oDbm.CreateParameters(1);
                oDbm.AddParameters(0, "@TYPE", "BINDDEPARTMENT");
                
                DT = oDbm.ExecuteDataSet(System.Data.CommandType.StoredProcedure, "USP_PROCESS").Tables[0];

                if (DT.Rows.Count > 0) 
                {
                    _objList = new List<string>();
                    //  _strRersult = Convert.ToString(DT.Rows[0][0].ToString());
                    for (int i = 0; i < DT.Rows.Count; i++)
                    {
                        ////_objsoDetails.Issue = Convert.ToString(DT.Rows[i][0].ToString());
                        ////_objsoDetails.createdon = Convert.ToString(DT.Rows[i][0].ToString());
                        ////_objsoDetails.Closedon = Convert.ToString(DT.Rows[i][0].ToString());
                        ////_objsoDetails.status = Convert.ToString(DT.Rows[i][0].ToString());
                        _objList.Add(Convert.ToString(DT.Rows[i][0].ToString()));
                    }

                }

                else
                {
                    _objList = null;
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
            return _objList;
        }

        public List<string> BINDPENDINGTICKET(string sDepartment,string sUserid)
        {
            DataTable DT = new DataTable();
            List<string> _objList = null;
            try
            {
                oDbm.Open();
                oDbm.CreateParameters(3);
                oDbm.AddParameters(0, "@TYPE", "BINDPENDINGTICKET");
                oDbm.AddParameters(1, "@DEPARTMENT", sDepartment);
                oDbm.AddParameters(2, "@USER_ID", sUserid);
                DT = oDbm.ExecuteDataSet(System.Data.CommandType.StoredProcedure, "USP_PROCESS").Tables[0];

                if (DT.Rows.Count > 0) 
                {
                    _objList = new List<string>();
                    //  _strRersult = Convert.ToString(DT.Rows[0][0].ToString());
                    for (int i = 0; i < DT.Rows.Count; i++)
                    {                   
                        ////_objsoDetails.Issue = Convert.ToString(DT.Rows[i][0].ToString());
                        ////_objsoDetails.createdon = Convert.ToString(DT.Rows[i][0].ToString());
                        ////_objsoDetails.Closedon = Convert.ToString(DT.Rows[i][0].ToString());
                        ////_objsoDetails.status = Convert.ToString(DT.Rows[i][0].ToString());
                        _objList.Add(Convert.ToString(DT.Rows[i][0].ToString()));
                    }

                }

                else
                {
                    _objList = null;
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
            return _objList;
        }

        public List<SO_Detail> GETDATABYTICKETNO(string sTicketNo)
        {
            DataTable DT = new DataTable();
            List<SO_Detail> _objList = null;
            try
            {
                oDbm.Open();
                oDbm.CreateParameters(2);
                oDbm.AddParameters(0, "@TYPE", "GETDATABYTICKETNO");
                oDbm.AddParameters(1, "@TICKETNO ", sTicketNo);
                DT = oDbm.ExecuteDataSet(System.Data.CommandType.StoredProcedure, "USP_PROCESS").Tables[0];

                if (DT.Rows.Count > 0) 
                {
                    _objList = new List<SO_Detail>();
                    //  _strRersult = Convert.ToString(DT.Rows[0][0].ToString());
                    for (int i = 0; i < DT.Rows.Count; i++)
                    {
                        SO_Detail _objsoDetails = new SO_Detail();
                        _objsoDetails.Priority = Convert.ToString(DT.Rows[i][0].ToString());
                        _objsoDetails.Issue = Convert.ToString(DT.Rows[i][1].ToString());
                        _objsoDetails.createdon = Convert.ToString(DT.Rows[i][2].ToString());
                        _objsoDetails.Closedon = Convert.ToString(DT.Rows[i][3].ToString());
                        _objsoDetails.status = Convert.ToString(DT.Rows[i][4].ToString());
                        _objsoDetails.Createdby = Convert.ToString(DT.Rows[i][5].ToString());
                      //  _objsoDetails.ClosedBy = Convert.ToString(DT.Rows[i][6].ToString());
                        _objList.Add(_objsoDetails);
                    }

                }

                else
                {
                    _objList = null;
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
            return _objList;
        }

        public List<SO_Detail> GETCLOSEDDATABYDEPART(string sDepartment, string sUserid)
        {
            DataTable DT = new DataTable();
            List<SO_Detail> _objList = null;
            try
            {
                oDbm.Open();
                oDbm.CreateParameters(3);
                oDbm.AddParameters(0, "@TYPE", "GETCLOSETICKTBYDPT");
                oDbm.AddParameters(1, "@DEPARTMENT ", sDepartment);
                oDbm.AddParameters(2, "@USER_ID", sUserid);
                DT = oDbm.ExecuteDataSet(System.Data.CommandType.StoredProcedure, "USP_PROCESS").Tables[0];

                if (DT.Rows.Count > 0) 
                {
                    _objList = new List<SO_Detail>();
                    //  _strRersult = Convert.ToString(DT.Rows[0][0].ToString());
                    for (int i = 0; i < DT.Rows.Count; i++)
                    {
                        SO_Detail _objsoDetails = new SO_Detail();
                        _objsoDetails.Ticketno = Convert.ToString(DT.Rows[i][0].ToString());
                        _objsoDetails.Priority = Convert.ToString(DT.Rows[i][1].ToString());
                        _objsoDetails.Issue = Convert.ToString(DT.Rows[i][2].ToString());
                        _objsoDetails.createdon = Convert.ToString(DT.Rows[i][3].ToString());
                        _objsoDetails.Closedon = Convert.ToString(DT.Rows[i][4].ToString());
                        _objsoDetails.status = Convert.ToString(DT.Rows[i][5].ToString());
                        _objsoDetails.Createdby = Convert.ToString(DT.Rows[i][6].ToString());
                        _objsoDetails.ClosedBy = Convert.ToString(DT.Rows[i][7].ToString());
                        _objList.Add(_objsoDetails);
                    }

                }

                else
                {
                    _objList = null;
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
            return _objList;
        }


        public List<string> BINDGETEGORY(string sDepartment)
        {
            DataTable DT = new DataTable();
            List<string> _objList = null;
            try
            {
                oDbm.Open();
                oDbm.CreateParameters(2);
                oDbm.AddParameters(0, "@TYPE", "GETCATEGORY");
                oDbm.AddParameters(1, "@DEPARTMENT", sDepartment);
                DT = oDbm.ExecuteDataSet(System.Data.CommandType.StoredProcedure, "USP_PROCESS").Tables[0];

                if (DT.Rows.Count > 0) 
                {
                    _objList = new List<string>();
                    //  _strRersult = Convert.ToString(DT.Rows[0][0].ToString());
                    for (int i = 0; i < DT.Rows.Count; i++)
                    {

                        _objList.Add(Convert.ToString(DT.Rows[i][0].ToString()));
                    }

                }

                else
                {
                    _objList = null;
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
            return _objList;
        }



    }
}
