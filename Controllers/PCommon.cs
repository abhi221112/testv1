using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.Configuration;

namespace WebApi
{
    public class PCommon
    {        
       // private static string _strcon = WebConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString; 
        private static string _strcon = ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString;
        public static string StrCon
        {
            get { return _strcon; }
            set
            {
                _strcon = value;
            }
        }
        private static string _strsqlcon = ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString; 
        public static string StrSqlCon
        {
            get { return _strsqlcon; }
            set
            {
                _strsqlcon = value;
            }
        }
        
        public static int SockPort { get; set; }
        public static string Datasource { get; set; }
        public static string Database { get; set; }
        public static string Username { get; set; }
        public static string Password { get; set; }
        private static string _ProjectName = "HMCL_Distributor_Mangment_System";
        public static string ProjectName { get { return _ProjectName; } }

        public string ConvertDataTableToJson(DataTable dataTable)
        {
            string jsonString = string.Empty;

            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                jsonString = JsonConvert.SerializeObject(dataTable, Formatting.Indented);
            }

            return jsonString;
        }

        public enum Status
        {
            N, // 0
            REC, // 1
            PUT, // 2
            DSP, // 3
            REQ//4
        }
    }
}
