using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.DynamicData;
using System.Web.Helpers;
using System.Web.Http;
using System.Web.Script.Services;
using System.Xml;
using WebApi.Models;
//using WebApi.Models.Receiving
namespace WebApi
{
    [RoutePrefix("api/Login")]
    public class LoginController : ApiController
    {
        [HttpGet]
        [Route("GETLOGIN")]

        public string Get([FromBody] object getData)
        {
            string strResult = "";
            try
            {
                string StrUserdtl = string.Empty;
                string Strdealar = string.Empty;
                string StrdbType = string.Empty;
                string StrPass = string.Empty;
                string Imei = string.Empty;
                string NewPassword = string.Empty;
                IEnumerable<string> headervalues;
                if (Request.Headers.TryGetValues("USERID", out headervalues))
                {
                    StrUserdtl = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("USERPSWD", out headervalues))
                {
                    StrPass = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("DBTYPE", out headervalues))
                {
                    StrdbType = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                //if (Request.Headers.TryGetValues("NewPassword", out headervalues))
                //{
                //    NewPassword = System.Web.HttpUtility.UrlDecode(headervalues.First());
                //}
                ////if (Request.Headers.TryGetValues("DEALERCODE", out headervalues))
                ////{
                ////    Strdealar = System.Web.HttpUtility.UrlDecode(headervalues.First());
                ////}
                ////if (Request.Headers.TryGetValues("IMIE", out headervalues))
                ////{
                ////    Imei = System.Web.HttpUtility.UrlDecode(headervalues.First());
                ////}



                DL_LOGIN dlobj = new DL_LOGIN();
                //StrdbType = System.Web.HttpUtility.UrlDecode(headervalues.First());
                strResult = dlobj.UserLogin(StrUserdtl, StrPass,StrdbType);

            }
            catch (Exception ex)
            {
                //// strResult = ex.Message;
                Login.mSatoLogger.LogMessage(SatoLib.EventNotice.EventTypes.evtError, "ResoluteAPI" + "  :: ROUTE  GETLOGIN :: Get() ", ex.Message);
                return ex.Message;
            }
            return strResult;
        }

        [HttpGet]
        [Route("GetChangePass")]

        public string GetChangePass([FromBody] object getData)
        {
            string strResult = "";
            try
            {
                string StrUserdtl = string.Empty;
                string Strdealar = string.Empty;
                string StrdbType = string.Empty;
                string StrPass = string.Empty;
                string Imei = string.Empty;
                string NewPassword = string.Empty;
                IEnumerable<string> headervalues;
                if (Request.Headers.TryGetValues("USERID", out headervalues))
                {
                    StrUserdtl = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("USERPSWD", out headervalues))
                {
                    StrPass = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("DBTYPE", out headervalues))
                {
                    StrdbType = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("NEWPASSWORD", out headervalues))
                {
                    NewPassword = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }

                DL_LOGIN dlobj = new DL_LOGIN();
                //StrdbType = System.Web.HttpUtility.UrlDecode(headervalues.First());
                strResult = dlobj.UserChangePass(StrUserdtl, StrPass, StrdbType, NewPassword);

            }
            catch (Exception ex)
            {
                //// strResult = ex.Message;
                Login.mSatoLogger.LogMessage(SatoLib.EventNotice.EventTypes.evtError, "ResoluteAPI" + "  :: ROUTE  GETLOGIN :: Get() ", ex.Message);
                return CustomStringMessage(ex.Message);
            }
            return strResult;
        }



        [HttpGet]
        [Route("GetVersion")]

        public string GetVersion([FromBody] object getData)
        {
            string strResult = "";
            try
            {
               
                string StrdbType = string.Empty;
                string AppName = string.Empty;
                IEnumerable<string> headervalues;
                if (Request.Headers.TryGetValues("DBTYPE", out headervalues))
                {
                    StrdbType = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("AppName", out headervalues))
                {
                    AppName = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
               
                DL_LOGIN dlobj = new DL_LOGIN();
                strResult = dlobj.GetAppVersionHht(StrdbType, AppName);

            }
            catch (Exception ex)
            {
                //// strResult = ex.Message;
                Login.mSatoLogger.LogMessage(SatoLib.EventNotice.EventTypes.evtError, "ResoluteAPI" + "  :: ROUTE  GetVersion HHT :: Get() ", ex.Message);
                return CustomStringMessage(ex.Message);
            }
            return strResult;
        }



        [HttpGet]
        [Route("GENRATE")]
        // [BasicAuthentication]
        ////public string Get(string StrUserdtl, string StrPass, string Strdealar, string Imei)
        public string GENRATE([FromBody] object getData)
        {
            string strResult = "";
            try
            {
                string Strticket = string.Empty;
                string Strdept = string.Empty;
                string Strprior = string.Empty;
                string strIssue = string.Empty;
                string strDesc = string.Empty;
                string strUser = string.Empty;

                IEnumerable<string> headervalues;
                if (Request.Headers.TryGetValues("TICKETNO", out headervalues))
                {
                    Strticket = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }

                if (Request.Headers.TryGetValues("DEPARTMENT", out headervalues))
                {
                    Strdept = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("PRIORITY", out headervalues))
                {
                    Strprior = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("ISSUE", out headervalues))
                {
                    strIssue = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }


                if (Request.Headers.TryGetValues("DESCRIPTION", out headervalues))
                {
                    strDesc = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }

                if (Request.Headers.TryGetValues("USER_ID", out headervalues))
                {
                    strUser = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                DL_INBOUND dlobj = new DL_INBOUND();
                strResult = dlobj.CreateTicket(Strticket, Strdept, Strprior, strIssue, strDesc, strUser);

            }
            catch (Exception ex)
            {
                //// strResult = ex.Message;
                Login.mSatoLogger.LogMessage(SatoLib.EventNotice.EventTypes.evtError, "ResoluteAPI" + "  :: ROUTE  GETLOGIN :: Get() ", ex.Message);
                return CustomStringMessage(ex.Message);
            }
            return strResult;
        }


        [HttpGet]
        [Route("GetPrn")]

        public string GetPrn([FromBody] object getData)
        {
            string strResult = "";
            try
            {
                string StrUserdtl = string.Empty;
                string SupplierCode = string.Empty;
                string StrdbType = string.Empty;
                string IP = string.Empty;
                string Port = string.Empty;
                string NewPassword = string.Empty;
                IEnumerable<string> headervalues;
                if (Request.Headers.TryGetValues("USERID", out headervalues))
                {
                    StrUserdtl = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("SupplierCode", out headervalues))
                {
                    SupplierCode = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("DBTYPE", out headervalues))
                {
                    StrdbType = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("IP", out headervalues))
                {
                    IP = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("Port", out headervalues))
                {
                    Port = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }

                DL_LOGIN dlobj = new DL_LOGIN();
                //StrdbType = System.Web.HttpUtility.UrlDecode(headervalues.First());
                strResult = dlobj.GetPrn(StrUserdtl, SupplierCode, StrdbType, IP, Port);

            }
            catch (Exception ex)
            {
                //// strResult = ex.Message;
                Login.mSatoLogger.LogMessage(SatoLib.EventNotice.EventTypes.evtError, "ResoluteAPI" + "  :: ROUTE  GETLOGIN :: Get() ", ex.Message);
                return CustomStringMessage(ex.Message);
            }
            return strResult;
        }

        [HttpGet]
        [Route("DeletePrn")]

        public string DeletePrn([FromBody] object getData)
        {
            string strResult = "";
            try
            {
                string StrUserdtl = string.Empty;
                string SupplierCode = string.Empty;
                string StrdbType = string.Empty;
                string IP = string.Empty;
                string Port = string.Empty;
                string NewPassword = string.Empty;
                string Barcode = string.Empty;
                
                IEnumerable<string> headervalues;
                if (Request.Headers.TryGetValues("USERID", out headervalues))
                {
                    StrUserdtl = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("SupplierCode", out headervalues))
                {
                    SupplierCode = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("DBTYPE", out headervalues))
                {
                    StrdbType = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("IP", out headervalues))
                {
                    IP = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("Port", out headervalues))
                {
                    Port = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("Barcode", out headervalues))
                {
                    Barcode = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                
                DL_LOGIN dlobj = new DL_LOGIN();
                //StrdbType = System.Web.HttpUtility.UrlDecode(headervalues.First());
                strResult = dlobj.DeletePrn(StrUserdtl, SupplierCode, StrdbType, IP, Port, Barcode);


            }
            catch (Exception ex)
            {
                //// strResult = ex.Message;
                Login.mSatoLogger.LogMessage(SatoLib.EventNotice.EventTypes.evtError, "ResoluteAPI" + "  :: ROUTE  GETLOGIN :: Get() ", ex.Message);
                return CustomStringMessage(ex.Message);
            }
            return strResult;
        }



        public static bool IsPropertyExist(dynamic settings, string name)
        {
            if (settings is ExpandoObject)
                return ((IDictionary<string, object>)settings).ContainsKey(name);

            return settings.GetType().GetProperty(name) != null;
        }

        // common function for custom message
        public HttpResponseMessage CustomMessage(HttpRequestMessage Request, string _sMSG)
        {
            var _sReturnMsg = new HttpResponseMessage();
            if (Convert.ToBoolean(ConfigurationManager.AppSettings["CustomMessage"]) == true)
            {
                _sReturnMsg = Request.CreateResponse(HttpStatusCode.Created, "There is some error please check");
            }
            else
            {
                _sReturnMsg = Request.CreateResponse(HttpStatusCode.Created, _sMSG);
            }
            return _sReturnMsg;


        }

        public string CustomStringMessage(string _sMSG)
        {
            var _sReturnMsg = "";
            if (Convert.ToBoolean(ConfigurationManager.AppSettings["CustomMessage"]) == true)
            {
                _sReturnMsg = "There is some error please check";
            }
            else
            {
                _sReturnMsg = _sMSG;
            }
            return _sReturnMsg;


        }




        [HttpGet]
        [Route("CREATE")]
        // [BasicAuthentication]
        ////public string Get(string StrUserdtl, string StrPass, string Strdealar, string Imei)
        public string CreateUser([FromBody] object getData)
        {
            string strResult = "";
            try
            {
                string strUser = string.Empty;
                string strpaswrd = string.Empty;
                string StrName = string.Empty;
                string StrEmail = string.Empty;
                string strPhone = string.Empty;
                string sdepart = string.Empty;


                IEnumerable<string> headervalues;
                if (Request.Headers.TryGetValues("USER_ID", out headervalues))
                {
                    strUser = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }

                if (Request.Headers.TryGetValues("PASSWORD", out headervalues))
                {
                    strpaswrd = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("USERNAME", out headervalues))
                {
                    StrName = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("EMAIL", out headervalues))
                {
                    StrEmail = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }


                if (Request.Headers.TryGetValues("PHONE", out headervalues))
                {
                    strPhone = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("DEPARTMENT", out headervalues))
                {
                    sdepart = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }

                DL_INBOUND dlobj = new DL_INBOUND();
                strResult = dlobj.CreateUser(strUser, strpaswrd, StrName, StrEmail, strPhone, sdepart);

            }
            catch (Exception ex)
            {
                //// strResult = ex.Message;
                Login.mSatoLogger.LogMessage(SatoLib.EventNotice.EventTypes.evtError, "ResoluteAPI" + "  :: ROUTE  GETLOGIN :: Get() ", ex.Message);
                return CustomStringMessage(ex.Message);
            }
            return strResult;
        }

        //[HttpPost]
        //[Route("UPLOADRCVLOGFILE")]
        //////[BasicAuthentication]
        //public HttpResponseMessage UploadRCVLogFile(HttpRequestMessage request)
        //{
        //    var _strResult = new HttpResponseMessage();
        //    try
        //    {
        //        string FromFileContent = this.Request.Content.ReadAsStringAsync().Result;
        //        DataTable dt = new DataTable();
        //        dt.Columns.Add("SVALUE", typeof(string));
        //        dt.Columns.Add("CONTENT", typeof(string));
        //        dt.Columns.Add("USER_ID", typeof(string));
        //        dt.Columns.Add("DEALER_CODE", typeof(string));
        //        dt.Columns.Add("SCANTIME", typeof(string));
        //        using (StringReader stringReader = new StringReader(FromFileContent))
        //        {
        //            // write here code to csv file to datatable and save data in database   
        //            string line = "";
        //            while ((line = stringReader.ReadLine()) != null)
        //            {
        //                if(line=="")
        //                {
        //                    continue;
        //                }
        //                string[] sdata = line.Split(',');
        //                DataRow dr = dt.NewRow();
        //                dr[0] =Convert.ToString(sdata[0].ToString());
        //                dr[1] = Convert.ToString(sdata[1].ToString());
        //                dr[2] = Convert.ToString(sdata[2].ToString());
        //                dr[3] = Convert.ToString(sdata[3].ToString());
        //                dr[4] = Convert.ToString(sdata[4].ToString());
        //                dt.Rows.Add(dr);
        //                dt.AcceptChanges();
        //            }
        //            if (dt.Rows.Count > 0)
        //            {
        //                // save dt in database
        //                DL_INBOUND _dlinbound = new DL_INBOUND();
        //                string sResult = _dlinbound.rcvLogDataUpload(dt);
        //                _strResult = Request.CreateResponse(HttpStatusCode.Created, sResult);
        //            }
        //            else
        //            {
        //                _strResult = Request.CreateResponse(HttpStatusCode.Created, "Not data Found");
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Login.mSatoLogger.LogMessage(SatoLib.EventNotice.EventTypes.evtError, "HMCL_DMS" + " ::  ROUTE UPLOADRCVLOGFILE:: UPLOADRCVLOGFILE ", ex.Message);
        //        return CustomMessage(Request, ex.Message);
        //        //// return _strResult = Request.CreateResponse(HttpStatusCode.Created, ex.Message);

        //    }
        //    return _strResult;

        //}

        [HttpGet]
        [Route("Get")]
        public ResponseModel Get()
        {
            ResponseModel _objResponseModel = new ResponseModel();

            Student _Student = new Student();
            _Student.Address = "ad";
            _Student.Email = "@gmail";
            _Student.ID = 1;


            //List<Student> students = new List<Student>();
            //students.Add(new Student
            //{
            //    ID = 101,
            //    Name = "Seam",
            //    Email = "seam@gmail.com",
            //    Address = "Dhaka,Bangladesh"
            //});
            //students.Add(new Student
            //{
            //    ID = 102,
            //    Name = "Mitila",
            //    Email = "mitila@gmail.com",
            //    Address = "Dhaka,Bangladesh"
            //});
            //students.Add(new Student
            //{
            //    ID = 104,
            //    Name = "Popy",
            //    Email = "popy@yahoo.com",
            //    Address = "Dhaka,Bangladesh"
            //});
            _objResponseModel.data = _Student;
            _objResponseModel.Status = true;
            _objResponseModel.Message = "Data Received successfully";
            return _objResponseModel;
        }



        [HttpGet]
        [Route("BINDPENDINGTICKET")]
        public IHttpActionResult BINDPENDINGTICKET([FromBody] object getData)
        {
            string sDepartment = string.Empty;
            string sUserid = string.Empty;
            List<String> _objList = new List<String>();
            try
            {
                IEnumerable<string> headervalues;
                if (Request.Headers.TryGetValues("DEPARTMENT", out headervalues))
                {
                    sDepartment = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("USERID", out headervalues))
                {
                    sUserid = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }


                DL_INBOUND dlobj = new DL_INBOUND();
                _objList = dlobj.BINDPENDINGTICKET(sDepartment, sUserid);//
                ////for (int i = 0; i < 10;i++ )
                ////{
                ////    SO_Detail _objsoDetails = new SO_Detail();
                ////    _objsoDetails.DH_ID = i.ToString();
                ////    _objsoDetails.DEALER_CODE = "DEALER_CODE" + i.ToString(); ;
                ////    _objsoDetails.SO_NO = "S"+i.ToString();
                ////    _objsoDetails.CUSTOMER_NAME = "CUSTOMER"+i.ToString();
                ////    _objsoDetails.ITEM_CODE = "ITEM_CODE" + i.ToString(); ;
                ////    _objsoDetails.ITEM_LINE_NO = "LINE_NO"+i.ToString();
                ////    _objsoDetails.ITEM_QTY = i;
                ////    _objsoDetails.SQTY = i;
                ////    _objList.Add(_objsoDetails);
                ////}


                if (_objList == null)
                {
                    return Json("No data Found");
                }
            }
            catch (Exception ex)
            {
                Login.mSatoLogger.LogMessage(SatoLib.EventNotice.EventTypes.evtError, "ResoluteAPI" + "  :: ROUTE  BINDPENDINGTICKET :: Get() ", ex.Message);
                return Json(ex.Message);
            }

            return Json(_objList);
        }



        [HttpGet]
        [Route("BINDDEPARTMENT")]
        public IHttpActionResult BINDDEPARTMENT([FromBody] object getData)
        {

            List<String> _objList = new List<String>();

            try
            {

                DL_INBOUND dlobj = new DL_INBOUND();
                _objList = dlobj.BINDDEPARTMENT();//
                ////for (int i = 0; i < 10;i++ )
                ////{
                ////    SO_Detail _objsoDetails = new SO_Detail();
                ////    _objsoDetails.DH_ID = i.ToString();
                ////    _objsoDetails.DEALER_CODE = "DEALER_CODE" + i.ToString(); ;
                ////    _objsoDetails.SO_NO = "S"+i.ToString();
                ////    _objsoDetails.CUSTOMER_NAME = "CUSTOMER"+i.ToString();
                ////    _objsoDetails.ITEM_CODE = "ITEM_CODE" + i.ToString(); ;
                ////    _objsoDetails.ITEM_LINE_NO = "LINE_NO"+i.ToString();
                ////    _objsoDetails.ITEM_QTY = i;
                ////    _objsoDetails.SQTY = i;
                ////    _objList.Add(_objsoDetails);
                ////}


                if (_objList == null)
                {
                    return Json("No data Found");
                }
            }

            catch (Exception ex)
            {
                Login.mSatoLogger.LogMessage(SatoLib.EventNotice.EventTypes.evtError, "ResoluteAPI" + "  :: ROUTE  BINDPENDINGTICKET :: Get() ", ex.Message);
                return Json(ex.Message);
            }
            return Json(_objList);
        }


        [HttpGet]
        [Route("GETDATABYTICKETNO")]
        public IHttpActionResult GetDataNo([FromBody] object getData)
        {
            string sTicketNo = string.Empty;
            List<SO_Detail> _objList = new List<SO_Detail>();
            try
            {
                IEnumerable<string> headervalues;
                if (Request.Headers.TryGetValues("TICKETNO", out headervalues))
                {
                    sTicketNo = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }

                DL_INBOUND dlobj = new DL_INBOUND();
                _objList = dlobj.GETDATABYTICKETNO(sTicketNo);//
                ////for (int i = 0; i < 10;i++ )
                ////{
                ////    SO_Detail _objsoDetails = new SO_Detail();
                ////    _objsoDetails.DH_ID = i.ToString();
                ////    _objsoDetails.DEALER_CODE = "DEALER_CODE" + i.ToString(); ;
                ////    _objsoDetails.SO_NO = "S"+i.ToString();
                ////    _objsoDetails.CUSTOMER_NAME = "CUSTOMER"+i.ToString();
                ////    _objsoDetails.ITEM_CODE = "ITEM_CODE" + i.ToString(); ;
                ////    _objsoDetails.ITEM_LINE_NO = "LINE_NO"+i.ToString();
                ////    _objsoDetails.ITEM_QTY = i;
                ////    _objsoDetails.SQTY = i;
                ////    _objList.Add(_objsoDetails);
                ////}


                if (_objList == null)
                {
                    return Json("No data Found");
                }
            }
            catch (Exception ex)
            {
                Login.mSatoLogger.LogMessage(SatoLib.EventNotice.EventTypes.evtError, "ResoluteAPI" + "  :: ROUTE  BINDPENDINGTICKET :: Get() ", ex.Message);
                return Json(ex.Message);
            }
            return Json(_objList);
        }

        [HttpGet]
        [Route("GETCLOSEDDATABYDEPART")]
        public IHttpActionResult GETCLOSEDDATABYDEPART([FromBody] object getData)
        {
            string sDepartment = string.Empty;
            string sUserid = string.Empty;
            List<SO_Detail> _objList = new List<SO_Detail>();
            try
            {
                IEnumerable<string> headervalues;
                if (Request.Headers.TryGetValues("DEPARTMENT", out headervalues))
                {
                    sDepartment = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("USERID", out headervalues))
                {
                    sUserid = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }

                DL_INBOUND dlobj = new DL_INBOUND();
                _objList = dlobj.GETCLOSEDDATABYDEPART(sDepartment, sUserid);//
                ////for (int i = 0; i < 10;i++ )
                ////{
                ////    SO_Detail _objsoDetails = new SO_Detail();
                ////    _objsoDetails.DH_ID = i.ToString();
                ////    _objsoDetails.DEALER_CODE = "DEALER_CODE" + i.ToString(); ;
                ////    _objsoDetails.SO_NO = "S"+i.ToString();
                ////    _objsoDetails.CUSTOMER_NAME = "CUSTOMER"+i.ToString();
                ////    _objsoDetails.ITEM_CODE = "ITEM_CODE" + i.ToString(); ;
                ////    _objsoDetails.ITEM_LINE_NO = "LINE_NO"+i.ToString();
                ////    _objsoDetails.ITEM_QTY = i;
                ////    _objsoDetails.SQTY = i;
                ////    _objList.Add(_objsoDetails);
                ////}


                if (_objList == null)
                {
                    return Json("No data Found");
                }
            }
            catch (Exception ex)
            {
                Login.mSatoLogger.LogMessage(SatoLib.EventNotice.EventTypes.evtError, "ResoluteAPI" + "  :: ROUTE  BINDPENDINGTICKET :: Get() ", ex.Message);
                return Json(ex.Message);
            }
            return Json(_objList);
        }

        [HttpGet]
        [Route("CLOSEDTICKET")]
        // [BasicAuthentication]
        ////public string Get(string StrUserdtl, string StrPass, string Strdealar, string Imei)
        public string closedTicket([FromBody] object getData)
        {
            string strResult = "";
            try
            {

                string sTicketNo = string.Empty;
                string sUserId = string.Empty;
                string sComment = string.Empty;

                IEnumerable<string> headervalues;
                if (Request.Headers.TryGetValues("USER_ID", out headervalues))
                {
                    sUserId = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }

                if (Request.Headers.TryGetValues("TICKETNO", out headervalues))
                {
                    sTicketNo = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }

                if (Request.Headers.TryGetValues("COMMENT", out headervalues))
                {
                    sComment = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }

                DL_INBOUND dlobj = new DL_INBOUND();
                strResult = dlobj.CloseTicket(sTicketNo, sUserId, sComment);

            }
            catch (Exception ex)
            {
                //// strResult = ex.Message;
                Login.mSatoLogger.LogMessage(SatoLib.EventNotice.EventTypes.evtError, "ResoluteAPI" + "  :: ROUTE  CLOSEDTICKET :: Get() ", ex.Message);
                return CustomStringMessage(ex.Message);
            }
            return strResult;
        }



        [HttpGet]
        [Route("GETCATEGORY")]
        public IHttpActionResult GETCATEGORY([FromBody] object getData)
        {
            string sDepartment = string.Empty;
            List<String> _objList = new List<String>();
            try
            {
                IEnumerable<string> headervalues;
                if (Request.Headers.TryGetValues("DEPARTMENT", out headervalues))
                {
                    sDepartment = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }


                DL_INBOUND dlobj = new DL_INBOUND();
                _objList = dlobj.BINDGETEGORY(sDepartment);//



                if (_objList == null)
                {
                    return Json("No data Found");
                }
            }
            catch (Exception ex)
            {
                Login.mSatoLogger.LogMessage(SatoLib.EventNotice.EventTypes.evtError, "ResoluteAPI" + "  :: ROUTE  BINDPENDINGTICKET :: Get() ", ex.Message);
                return Json(ex.Message);
            }

            return Json(_objList);
        }


        [HttpGet]
        [Route("REOPEN")]

        public string REOPEN([FromBody] object getData)
        {
            string strResult = "";
            try
            {
                string StrTICKETNO = string.Empty;
                string StrCOMMENT = string.Empty;
                string Suserid = string.Empty;

                IEnumerable<string> headervalues;
                if (Request.Headers.TryGetValues("TICKETNO", out headervalues))
                {
                    StrTICKETNO = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }

                if (Request.Headers.TryGetValues("COMMENT", out headervalues))
                {
                    StrCOMMENT = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("USERID", out headervalues))
                {
                    Suserid = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }


                DL_INBOUND dlobj = new DL_INBOUND();
                strResult = dlobj.REOPEN(StrTICKETNO, StrCOMMENT, Suserid);

            }
            catch (Exception ex)
            {
                //// strResult = ex.Message;
                Login.mSatoLogger.LogMessage(SatoLib.EventNotice.EventTypes.evtError, "ResoluteAPI" + "  :: ROUTE  GETLOGIN :: Get() ", ex.Message);
                return CustomStringMessage(ex.Message);
            }
            return strResult;
        }

    }

}
