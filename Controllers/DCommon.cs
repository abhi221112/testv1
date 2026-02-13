using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Configuration;

namespace WebApi
{
    public class DCommon
    {
        PCommon oPCommon = new PCommon();

        public DBManager OracleDBProvider()
        {
            try
            {
                DBManager oManager = new DBManager(DataProvider.Oracle, PCommon.StrCon);
                return oManager;
            }
            catch (Exception ex)
            { throw ex; }
        }

        public DBManager SqlDBProvider()
        {
            try
            {
                DBManager oManager = new DBManager(DataProvider.SqlServer, PCommon.StrSqlCon);
                return oManager;
            }
            catch (Exception ex)
            { throw ex; }
        }
    }


  
}
