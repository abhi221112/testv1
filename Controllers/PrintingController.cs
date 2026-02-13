using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.Helpers;
using System.Web.Http;
using System.Web.Script.Services;
using System.Xml;
using WebApi.Models;
using WebApi.PL;
//using WebApi.Models.Receiving
namespace WebApi
{
    [RoutePrefix("api/Printing")]
    public class PrintingController : ApiController
    {
        [HttpGet]
        [Route("GETLOGIN")]
        public string GetLogin([FromBody] object getData)
        {
            string json = "";
            DataTable dt = new DataTable();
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
                if (Request.Headers.TryGetValues("NewPassword", out headervalues))
                {
                    NewPassword = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }

                DL_LOGIN dlobj = new DL_LOGIN();
                //StrdbType = System.Web.HttpUtility.UrlDecode(headervalues.First());
                dt = dlobj.UserLoginPC(StrdbType, StrUserdtl, StrPass, NewPassword);
                PCommon PC = new PCommon();
                json = PC.ConvertDataTableToJson(dt);

            }
            catch (Exception ex)
            {
                //// strResult = ex.Message;
                Login.mSatoLogger.LogMessage(SatoLib.EventNotice.EventTypes.evtError, "ResoluteAPI" + "  :: ROUTE  GETLOGIN :: Get() ", ex.Message);
                return CustomStringMessage(ex.Message);
            }
            return (json);
        }


        [HttpGet]
        [Route("GETAPPVERSION")]
        public string GetAppVersion([FromBody] object getData)
        {
            string json = "";
            DataTable dt = new DataTable();
            try
            {
                string AppName = string.Empty;
                string Strdealar = string.Empty;
                string StrdbType = string.Empty;
                string StrPass = string.Empty;
                string Imei = string.Empty;
                string NewPassword = string.Empty;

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
                //StrdbType = System.Web.HttpUtility.UrlDecode(headervalues.First());
                dt = dlobj.GetAppVersion(StrdbType, AppName);
                PCommon PC = new PCommon();
                json = PC.ConvertDataTableToJson(dt);

            }
            catch (Exception ex)
            {
                //// strResult = ex.Message;
                Login.mSatoLogger.LogMessage(SatoLib.EventNotice.EventTypes.evtError, "ResoluteAPI" + "  :: ROUTE  GetAppVersion :: Get() ", ex.Message);
                return CustomStringMessage(ex.Message);
            }
            return (json);
        }



        [HttpGet]
        [Route("AppDownloader")]
        public string AppDownloader([FromBody] object getData)
        {
            string json = "";
            DataTable dt = new DataTable();
            try
            {
                string AppName = string.Empty;
                string Strdealar = string.Empty;
                string StrdbType = string.Empty;
                string StrPass = string.Empty;
                string Imei = string.Empty;
                string NewPassword = string.Empty;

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
                //StrdbType = System.Web.HttpUtility.UrlDecode(headervalues.First());
                dt = dlobj.AppDownloader(StrdbType, AppName);
                PCommon PC = new PCommon();
                if (dt.Rows.Count > 0)
                {
                    json = PC.ConvertDataTableToJson(dt);
                }
                else
                {
                    json = "";
                }


            }
            catch (Exception ex)
            {
                //// strResult = ex.Message;
                Login.mSatoLogger.LogMessage(SatoLib.EventNotice.EventTypes.evtError, "ResoluteAPI" + "  :: ROUTE  GETLOGIN :: Get() ", ex.Message);
                return CustomStringMessage(ex.Message);
            }
            return (json);
        }

        [HttpGet]
        [Route("AppDownload")]
        public string AppDownload([FromBody] object getData)
        {
            string json = "";
            DataTable dt = new DataTable();
            try
            {
                string AppName = string.Empty;
                string Strdealar = string.Empty;
                string StrdbType = string.Empty;
                string StrPass = string.Empty;
                string Imei = string.Empty;
                string NewPassword = string.Empty;

                IEnumerable<string> headervalues;
                if (Request.Headers.TryGetValues("DBTYPE", out headervalues))
                {
                    StrdbType = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }



                DL_LOGIN dlobj = new DL_LOGIN();
                //StrdbType = System.Web.HttpUtility.UrlDecode(headervalues.First());
                dt = dlobj.AppDownload(StrdbType);
                PCommon PC = new PCommon();
                json = PC.ConvertDataTableToJson(dt);

            }
            catch (Exception ex)
            {
                //// strResult = ex.Message;
                Login.mSatoLogger.LogMessage(SatoLib.EventNotice.EventTypes.evtError, "ResoluteAPI" + "  :: ROUTE  GetAppVersion :: Get() ", ex.Message);
                return CustomStringMessage(ex.Message);
            }
            return (json);
        }



        [HttpGet]
        [Route("GETMENURIGHT")]
        public string GetMenuRight([FromBody] object getData)
        {
            string json = "";
            DataTable dt = new DataTable();
            try
            {
                string dbType = string.Empty;
                string GroupName = string.Empty;
                bool IsActive = false;
                int ModuleId = 0;
                bool Add = false;
                bool Update = false;
                bool Delete = false;
                bool HasRight = false;
                string CreatedBy = string.Empty;
                int GroupID = 0;
                string SupplierCode = string.Empty;

                IEnumerable<string> headervalues;
                if (Request.Headers.TryGetValues("DbType", out headervalues))
                {
                    dbType = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("GroupName", out headervalues))
                {
                    GroupName = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("CreatedBy", out headervalues))
                {
                    CreatedBy = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("SupplierCode", out headervalues))
                {
                    SupplierCode = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("GroupID", out headervalues))
                {
                    GroupID = Convert.ToInt32(System.Web.HttpUtility.UrlDecode(headervalues.First()));
                }

                DL_GROUP_MASTER dlobj = new DL_GROUP_MASTER();

                dt = dlobj.DL_ExecuteTask(dbType, GroupName, IsActive, ModuleId, Add, Update, Delete, HasRight, CreatedBy, GroupID, SupplierCode);
                PCommon PC = new PCommon();
                json = PC.ConvertDataTableToJson(dt);

            }
            catch (Exception ex)
            {
                //// strResult = ex.Message;
                Login.mSatoLogger.LogMessage(SatoLib.EventNotice.EventTypes.evtError, "ResoluteAPI" + "  :: ROUTE  GETLOGIN :: Get() ", ex.Message);
                return CustomStringMessage(ex.Message);
            }
            return (json);
        }

        [HttpGet]
        [Route("PRINT")]
        public string GetKANBAN_PRINT([FromBody] object getData)
        {
            PL_KanbanPrin obj = new PL_KanbanPrin();
            string json = "";
            DataTable dt = new DataTable();
            try
            {
                IEnumerable<string> headervalues;

                if (Request.Headers.TryGetValues("TYPE", out headervalues))
                {
                    obj.DbType = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("CompanyCode", out headervalues))
                {
                    obj.CompanyCode = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("PlantCode", out headervalues))
                {
                    obj.PlantCode = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("StationNo", out headervalues))
                {
                    obj.StationNo = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("SupplierCode", out headervalues))
                {
                    obj.SupplierCode = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("SupplierPartNo", out headervalues))
                {
                    obj.SupplierPartNo = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("PartNo", out headervalues))
                {
                    obj.PartNo = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("LotNo1", out headervalues))
                {
                    obj.LotNo1 = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("TagType", out headervalues))
                {
                    obj.TagType = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("Weight", out headervalues))
                {
                    obj.Weight = Convert.ToDecimal(System.Web.HttpUtility.UrlDecode(headervalues.First()));
                }
                if (Request.Headers.TryGetValues("Qty", out headervalues))
                {
                    obj.Qty = Convert.ToInt32(System.Web.HttpUtility.UrlDecode(headervalues.First()));
                }
                if (Request.Headers.TryGetValues("RM_Material", out headervalues))
                {
                    obj.RM_Material = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("LotNo2", out headervalues))
                {
                    obj.LotNo2 = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("PrintedBy", out headervalues))
                {
                    obj.CreatedBy = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }

                if (Request.Headers.TryGetValues("OldBarcode", out headervalues))
                {
                    obj.OldBarcode = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("Grossweight", out headervalues))
                {
                    obj.Grossweight = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }

                DL_KanbanPrint dlobj = new DL_KanbanPrint();
                PCommon PC = new PCommon();
                dt = dlobj.DL_ExecuteTask(obj);
                if (dt.Rows.Count > 0)
                {
                    json = PC.ConvertDataTableToJson(dt);
                }
                else
                {
                    json = "";
                }


            }
            catch (Exception ex)
            {
                //// strResult = ex.Message;
                Login.mSatoLogger.LogMessage(SatoLib.EventNotice.EventTypes.evtError, "ResoluteAPI" + "  :: ROUTE  GETLOGIN :: Get() ", ex.Message);
                return CustomStringMessage(ex.Message);
            }
            return (json);
        }

        //[HttpGet]
        //[Route("GETPRINTIMG")]
        //public byte[] GetImagedddd([FromBody] string ID)
        //{
        //    string strResult = "";
        //    PL_KanbanPrin obj = new PL_KanbanPrin();
        //    byte[] json = null;
        //    DataTable dt = new DataTable();
        //    try
        //    {
        //        obj.SupplierPartNo = ID;
        //        //IEnumerable<string> headervalues;

        //        //if (Request.Headers.TryGetValues("TYPE", out headervalues))
        //        //{
        //        //    obj.DbType = System.Web.HttpUtility.UrlDecode(headervalues.First());
        //        //}
        //        //if (Request.Headers.TryGetValues("CompanyCode", out headervalues))
        //        //{
        //        //    obj.CompanyCode = System.Web.HttpUtility.UrlDecode(headervalues.First());
        //        //}
        //        //if (Request.Headers.TryGetValues("PlantCode", out headervalues))
        //        //{
        //        //    obj.PlantCode = System.Web.HttpUtility.UrlDecode(headervalues.First());
        //        //}
        //        //if (Request.Headers.TryGetValues("StationNo", out headervalues))
        //        //{
        //        //    obj.StationNo = System.Web.HttpUtility.UrlDecode(headervalues.First());
        //        //}
        //        //if (Request.Headers.TryGetValues("SupplierCode", out headervalues))
        //        //{
        //        //    obj.SupplierCode = System.Web.HttpUtility.UrlDecode(headervalues.First());
        //        //}
        //        //if (Request.Headers.TryGetValues("SupplierPartNo", out headervalues))
        //        //{
        //        //    obj.SupplierPartNo = System.Web.HttpUtility.UrlDecode(headervalues.First());
        //        //}
        //        //if (Request.Headers.TryGetValues("PartNo", out headervalues))
        //        //{
        //        //    obj.PartNo = System.Web.HttpUtility.UrlDecode(headervalues.First());
        //        //}
        //        //if (Request.Headers.TryGetValues("LotNo1", out headervalues))
        //        //{
        //        //    obj.LotNo1 = System.Web.HttpUtility.UrlDecode(headervalues.First());
        //        //}
        //        //if (Request.Headers.TryGetValues("TagType", out headervalues))
        //        //{
        //        //    obj.TagType = System.Web.HttpUtility.UrlDecode(headervalues.First());
        //        //}
        //        //if (Request.Headers.TryGetValues("Weight", out headervalues))
        //        //{
        //        //    obj.Weight = Convert.ToDecimal(System.Web.HttpUtility.UrlDecode(headervalues.First()));
        //        //}
        //        //if (Request.Headers.TryGetValues("Qty", out headervalues))
        //        //{
        //        //    obj.Qty = Convert.ToInt32(System.Web.HttpUtility.UrlDecode(headervalues.First()));
        //        //}
        //        //if (Request.Headers.TryGetValues("RM_Material", out headervalues))
        //        //{
        //        //    obj.RM_Material = System.Web.HttpUtility.UrlDecode(headervalues.First());
        //        //}
        //        //if (Request.Headers.TryGetValues("LotNo2", out headervalues))
        //        //{
        //        //    obj.LotNo2 = System.Web.HttpUtility.UrlDecode(headervalues.First());
        //        //}
        //        //if (Request.Headers.TryGetValues("PrintedBy", out headervalues))
        //        //{
        //        //    obj.CreatedBy = System.Web.HttpUtility.UrlDecode(headervalues.First());
        //        //}

        //        DL_KanbanPrint dlobj = new DL_KanbanPrint();
        //        PCommon PC = new PCommon();
        //        dt = dlobj.GetImage(obj);
        //        json = (Byte[])dt.Rows[0]["SupplierPartImage"];
        //        // json = dlobj.GetImage(obj);
        //        //if (dt.Rows.Count > 0)
        //        //{
        //        //    json = PC.ConvertDataTableToJson(dt);
        //        //}
        //        //else
        //        //{
        //        //    json = "";
        //        //}

        //    }
        //    catch (Exception ex)
        //    {
        //        //// strResult = ex.Message;
        //        Login.mSatoLogger.LogMessage(SatoLib.EventNotice.EventTypes.evtError, "ResoluteAPI" + "  :: ROUTE  GETLOGIN :: Get() ", ex.Message);
        //        //return CustomStringMessage(ex.Message);
        //    }
        //    return json;
        //}


        [HttpGet]
        [Route("PRINTREWORK")]
        public string KANBAN_PRINT_REWORK([FromBody] object getData)
        {
            PL_ReworkKanbanPrint obj = new PL_ReworkKanbanPrint();
            string json = "";
            DataTable dt = new DataTable();
            try
            {
                IEnumerable<string> headervalues;

                if (Request.Headers.TryGetValues("TYPE", out headervalues))
                {
                    obj.DbType = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("CompanyCode", out headervalues))
                {
                    obj.CompanyCode = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("PlantCode", out headervalues))
                {
                    obj.PlantCode = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("StationNo", out headervalues))
                {
                    obj.StationNo = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("SupplierCode", out headervalues))
                {
                    obj.SupplierCode = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("SupplierPartNo", out headervalues))
                {
                    obj.SupplierPartNo = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("PartNo", out headervalues))
                {
                    obj.PartNo = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("LotNo1", out headervalues))
                {
                    obj.LotNo1 = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("TagType", out headervalues))
                {
                    obj.TagType = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("Weight", out headervalues))
                {
                    obj.Weight = Convert.ToDecimal(System.Web.HttpUtility.UrlDecode(headervalues.First()));
                }
                if (Request.Headers.TryGetValues("Qty", out headervalues))
                {
                    obj.Qty = Convert.ToInt32(System.Web.HttpUtility.UrlDecode(headervalues.First()));
                }
                if (Request.Headers.TryGetValues("RM_Material", out headervalues))
                {
                    obj.RM_Material = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("LotNo2", out headervalues))
                {
                    obj.LotNo2 = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("CreatedBy", out headervalues))
                {
                    obj.CreatedBy = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("Barcode", out headervalues))
                {
                    obj.Barcode = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("Grossweight", out headervalues))
                {
                    obj.Grossweight = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }

                DL_ReworkKanbanPrint dlobj = new DL_ReworkKanbanPrint();

                dt = dlobj.DL_ExecuteTask(obj);
                PCommon PC = new PCommon();
                json = PC.ConvertDataTableToJson(dt);

            }
            catch (Exception ex)
            {
                //// strResult = ex.Message;
                Login.mSatoLogger.LogMessage(SatoLib.EventNotice.EventTypes.evtError, "ResoluteAPI" + "  :: ROUTE  GETLOGIN :: Get() ", ex.Message);
                return CustomStringMessage(ex.Message);
            }
            return (json);
        }


        [HttpGet]
        [Route("GETPRINTIMG")]
        //[Route("api/image/{id}")]

        public HttpResponseMessage GetImage(string SupplierPart)
        {

            PL_KanbanPrin obj = new PL_KanbanPrin();

            byte[] imageData = null;

            IEnumerable<string> headervalues;


            obj.SupplierPartNo = SupplierPart;
            DL_KanbanPrint dlobj = new DL_KanbanPrint();

            imageData = dlobj.GetImage_Print(obj);

            if (imageData != null)
            {
                // Send the image data as a byte array in the response
                HttpResponseMessage response = new HttpResponseMessage(System.Net.HttpStatusCode.OK)
                {
                    Content = new ByteArrayContent(imageData)
                };
                response.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg");
                return response;
            }
            else
            {
                return new HttpResponseMessage(System.Net.HttpStatusCode.NotFound);
            }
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



    }

}
