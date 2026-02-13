using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls.WebParts;
using WebApi.Models;
using WebApi.PL;

namespace WebApi
{
    public class DL_ReworkKanbanPrint : DCommon
    {
        DBManager oDbm;
        DCommon oDlcom = null;
        PCommon oPlcom = null;

        public DL_ReworkKanbanPrint()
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


        public DataTable DL_ExecuteTask(PL_ReworkKanbanPrint obj)
        {
            DataTable DT = new DataTable();
            string _strRersult = string.Empty;
            try
            {
                oDbm.Open();
                oDbm.CreateParameters(19);
                oDbm.AddParameters(0, "@TYPE", obj.DbType);
                oDbm.AddParameters(1, "@CompanyCode", obj.CompanyCode);
                oDbm.AddParameters(2, "@PlantCode", obj.PlantCode);
                oDbm.AddParameters(3, "@StationNo", obj.StationNo);
                oDbm.AddParameters(4, "@SupplierCode", obj.SupplierCode);
                oDbm.AddParameters(5, "@CustomerCode", obj.CustomerCode);
                oDbm.AddParameters(6, "@SupplierPartNo",   obj.SupplierPartNo);
                oDbm.AddParameters(7, "@PartNo", obj.PartNo);
                oDbm.AddParameters(8, "@LotNo1", obj.LotNo1);
                oDbm.AddParameters(9, "@LotNo2", obj.LotNo2);
                oDbm.AddParameters(10, "@TagType", obj.TagType);
                oDbm.AddParameters(11, "@Weight", obj.Weight);
                oDbm.AddParameters(12, "@Qty", obj.Qty);
                oDbm.AddParameters(13, "@IsMixedLot", obj.IsMixedLot);
                oDbm.AddParameters(14, "@RunningSNNo", obj.RunningSNNo);
                oDbm.AddParameters(15, "@RM_Material", obj.RM_Material);
                oDbm.AddParameters(16, "@PrintedBy", obj.CreatedBy);
                oDbm.AddParameters(17, "@Barcode", obj.Barcode);
                oDbm.AddParameters(18, "@Grossweight", obj.Grossweight);
                DT = oDbm.ExecuteDataSet(System.Data.CommandType.StoredProcedure, "PRC_Print_Rework_Kanban").Tables[0];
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
