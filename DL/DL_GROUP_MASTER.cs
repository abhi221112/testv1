using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using WebApi.Models;

namespace WebApi
{
    public class DL_GROUP_MASTER : DCommon
    {
        DBManager oDbm;
        DCommon oDlcom = null;
        PCommon oPlcom = null;

        public DL_GROUP_MASTER()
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


        public DataTable DL_ExecuteTask(string dbType, string GroupName, bool IsActive,int ModuleId,bool Add,bool Update,bool Delete,bool HasRight,string CreatedBy,int GroupID,string SupplierCode)
        {
            DataTable DT = new DataTable();
            string _strRersult = string.Empty;
            try
            {
                oDbm.Open();
                oDbm.CreateParameters(13);
                oDbm.AddParameters(0, "@Type", dbType);
                oDbm.AddParameters(1, "@GroupName", GroupName);
                oDbm.AddParameters(2, "@IsActive", IsActive);
                oDbm.AddParameters(3, "@ModuleId", ModuleId);
                oDbm.AddParameters(4, "@Add", Add);
                oDbm.AddParameters(5, "@Update", Update);
                oDbm.AddParameters(6, "@Delete", Delete);
                oDbm.AddParameters(7, "@ViewRights", HasRight);
                oDbm.AddParameters(8, "@CreatedBy", CreatedBy);
                oDbm.AddParameters(9, "@ModifiedBy", CreatedBy);
                oDbm.AddParameters(10, "@PlantCode", CreatedBy);
                oDbm.AddParameters(11, "@GroupID", GroupID);
                oDbm.AddParameters(12, "@SupplierCode", SupplierCode);
                DT = oDbm.ExecuteDataSet(System.Data.CommandType.StoredProcedure, "PRC_SupplierGroupMaster").Tables[0];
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
