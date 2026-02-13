using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Reflection;
using System.Web;
using System.Web.Http;
using WebApi.Models;

namespace WebApi
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {

            // Web API configuration and services
            // Web API routes
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
         
            config.Formatters.Remove(GlobalConfiguration.Configuration.Formatters.JsonFormatter);
          
               config.Formatters.XmlFormatter.AddQueryStringMapping("$format","xml", "application/xml");
               ////var xml = GlobalConfiguration.Configuration.Formatters.XmlFormatter;
               ////xml.UseXmlSerializer = true;
               config.Formatters.XmlFormatter.UseXmlSerializer = true;

               string sLogPath = ConfigurationManager.AppSettings["LogFilePath"].ToString();
               string sPath = HttpContext.Current.Server.MapPath(sLogPath);
               DirectoryInfo _dir = null;
               _dir = new DirectoryInfo(sPath);
               if (_dir.Exists == false)
               {
                   _dir.Create();
                   Directory.CreateDirectory(_dir.ToString() + "log\\");
               }
               SatoLib.SatoLogger _obj = new SatoLib.SatoLogger();
               _obj.ChangeInterval = SatoLib.SatoLogger.ChangeIntervals.ciHourly;
               _obj.EnableLogFiles = true;
               _obj.LogDays = 30;
               _obj.LogFilesExt = "Log";
               _obj.LogFilesPath = sPath;
               _obj.LogFilesPrefix = "DENSO_SUP";
               _obj.StartLogging();
               _obj.LogMessage(SatoLib.EventNotice.EventTypes.evtInfo, "SatoAppsInitialize" + "  ::  Main", "Initializing Application.......on " );
               Login.mSatoLogger = _obj;
               _obj.StopLogging();
               _obj = null;
               Login.mSatoLogger.LogMessage(SatoLib.EventNotice.EventTypes.evtData, Assembly.GetExecutingAssembly().GetName() + "::" + MethodBase.GetCurrentMethod().Name + "  " , "AppInitialize");
               Login.mSatoLogger.StartLogging();
               
        }
    }
}
