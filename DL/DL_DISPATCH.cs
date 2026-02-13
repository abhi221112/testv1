using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using WebApi.Models;

namespace WebApi
{
    public class DL_DISPATCH : DCommon
    {
        DBManager oDbm;
        DCommon oDlcom = null;
        PCommon oPlcom = null;

        public DL_DISPATCH()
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

        public string DL_Execute(string dbType,string compCode,string supCode,string processType,string asnBarcode,string spsBarcode,string kanbanBarcode,string createdBy)
        {
            DataTable DT = new DataTable();
            string _strRersult = string.Empty;
            try
            {
                oDbm.Open();
                oDbm.CreateParameters(8);
                oDbm.AddParameters(0, "@Type", dbType);
                oDbm.AddParameters(1, "@COMP_CODE", compCode);
                oDbm.AddParameters(2, "@SUP_CODE", supCode);
                oDbm.AddParameters(3, "@PROCESS_TYPE", processType);
                oDbm.AddParameters(4, "@ASN_BARCODE", asnBarcode);
                oDbm.AddParameters(5, "@SPS_BARCODE", spsBarcode);
                oDbm.AddParameters(6, "@KANBAN_BARCODE", kanbanBarcode);
                oDbm.AddParameters(7, "@CREATED_BY", createdBy);

                DT = oDbm.ExecuteDataSet(System.Data.CommandType.StoredProcedure, "PRC_KANBAN_DISPATCH").Tables[0];

                if (DT.Rows.Count > 0) 
                {
                    if (DT.Rows[0][0].ToString() == "Y")
                    {
                        _strRersult = clsMsgRule.sValid + "~" + DtToString(DT);
                    }
                    else if (DT.Columns[0].ColumnName != "RESULT")
                    {
                        _strRersult = clsMsgRule.sValid + "~" + DtToString(DT);
                    }
                    else
                    {
                        _strRersult = clsMsgRule.sInValid + "~" + DtToString(DT);
                    }
                }

                else
                {
                    _strRersult = clsMsgRule.sInValid + "~Data Not Found";
                   // _strRersult = "Data Not Saved";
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

        



    }
}
