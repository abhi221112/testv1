using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace WebApi
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            //Response.Headers.Remove("server");
        }

        //protected void Application_beginReuest(object sender,EventArgs e)
        //{
        //    var application = sender as HttpApplication;
        //    if(application !=null && application.Context!=null)
        //    {
        //        application.Context.Response.Headers.Remove("server");
        //    }
        //}
    }
}
