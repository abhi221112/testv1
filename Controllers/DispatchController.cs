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
using System.Web.Http;
using System.Web.Script.Services;
using System.Xml;
using WebApi.Models;
//using WebApi.Models.Receiving
namespace WebApi
{
    [RoutePrefix("api/Dispatch")]
    public class DispatchController : ApiController
    {
        [HttpGet]
        [Route("DISPATCH")]
        
        public string Get([FromBody]object getData)
        {
            string strResult = "";
            try
            {
                string strDbtype = string.Empty;
                string strCompCode = string.Empty;
                string strSupCode = string.Empty;
                string strProcess = string.Empty;
                string strASN = string.Empty;
                string strSPS = string.Empty;
                string strKanbanBarcode = string.Empty;
                string strCreatedBy = string.Empty;
               
                IEnumerable<string> headervalues;
                if (Request.Headers.TryGetValues("DBTYPE", out headervalues))
                {
                    strDbtype = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }

                if (Request.Headers.TryGetValues("COMPCODE", out headervalues))
                {
                    strCompCode = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("SUPCODE", out headervalues))
                {
                    strSupCode = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("PROCODE", out headervalues))
                {
                    strProcess = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("ASN", out headervalues))
                {
                    strASN = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("SPS", out headervalues))
                {
                    strSPS = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("KANBAN", out headervalues))
                {
                    strKanbanBarcode = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }
                if (Request.Headers.TryGetValues("CREATEDBY", out headervalues))
                {
                    strCreatedBy = System.Web.HttpUtility.UrlDecode(headervalues.First());
                }

                DL_DISPATCH dlobj = new DL_DISPATCH();
                strResult = dlobj.DL_Execute(strDbtype,strCompCode,strSupCode,strProcess,strASN,strSPS,strKanbanBarcode,strCreatedBy);
            }
            catch (Exception ex)
            {
                //// strResult = ex.Message;
                Login.mSatoLogger.LogMessage(SatoLib.EventNotice.EventTypes.evtError, "ResoluteAPI" + "  :: ROUTE  SAVE_DISPATRCH :: SAVE() ", ex.Message);
                return ex.Message;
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

   

    }

}
