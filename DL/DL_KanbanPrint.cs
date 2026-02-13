using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls.WebParts;
using WebApi.Models;
using WebApi.PL;

namespace WebApi
{
    public class DL_KanbanPrint : DCommon
    {
        DBManager oDbm;
        DCommon oDlcom = null;
        PCommon oPlcom = null;

        public DL_KanbanPrint()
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



        public string UserLogin(string dbType, string _sLoginID, string _sPassword)
        {
            DataTable DT = new DataTable();
            string _strRersult = string.Empty;
            try
            {
                oDbm.Open();
                oDbm.CreateParameters(3);
                oDbm.AddParameters(0, "@Type", dbType);
                oDbm.AddParameters(1, "@UserID", _sLoginID);
                oDbm.AddParameters(2, "@Password", _sPassword);

                DT = oDbm.ExecuteDataSet(System.Data.CommandType.StoredProcedure, "PRC_UserSupplier_EndUser").Tables[0];

                if (DT.Rows.Count > 0)
                {
                    for (int i = 0; i < DT.Rows.Count; i++)
                    {
                        _strRersult += Convert.ToString(DT.Rows[i]["SupplierCode"].ToString() + "|" + DT.Rows[i]["SupplierPlantCode"].ToString() + "|" + DT.Rows[i]["PackingStation"].ToString()
                            + "|" + DT.Rows[i]["UserID"].ToString() + "|" + DT.Rows[i]["USERNAME"].ToString() + "|" + DT.Rows[i]["PASSWORD"].ToString() + "|" + DT.Rows[i]["EmailId"].ToString()
                            + "|" + DT.Rows[i]["GroupID"].ToString() + "|" + DT.Rows[i]["GroupName"].ToString() + "|" + DT.Rows[i]["CreatedBy"].ToString() + "|" + DT.Rows[i]["CreatedOn"].ToString() + "|");
                    }
                    _strRersult = _strRersult.Trim('|');
                    // _strRersult = clsMsgRule.sValid + "~" + DtToString(DT);
                }
                else
                {
                    //_strRersult = clsMsgRule.sInValid + "~Invalid User Id or Password";
                    _strRersult = "INVALID USER ID OR PASSWORD";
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

        public DataTable GetImage(PL_KanbanPrin obj)
        {
            DataTable DT = new DataTable();
            string _strRersult = string.Empty;
            try
            {
                oDbm.Open();
                oDbm.CreateParameters(18);
                oDbm.AddParameters(0, "@TYPE", "GET_PRINT_IMAGE");
                oDbm.AddParameters(1, "@CompanyCode", obj.CompanyCode);
                oDbm.AddParameters(2, "@PlantCode", obj.PlantCode);
                oDbm.AddParameters(3, "@StationNo", obj.StationNo);
                oDbm.AddParameters(4, "@SupplierCode", obj.SupplierCode);
                oDbm.AddParameters(5, "@CustomerCode", obj.CustomerCode);
                oDbm.AddParameters(6, "@SupplierPartNo", obj.SupplierPartNo);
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
                oDbm.AddParameters(17, "@OldBarcode", obj.OldBarcode);
                DT = oDbm.ExecuteDataSet(System.Data.CommandType.StoredProcedure, "PRC_PrintKanban").Tables[0];
                //if (DT.Rows.Count > 0)
                //{
                //    _strRersult += Convert.ToString(DT.Rows[0]["SupplierPartImage"].ToString());
                //}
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


        public byte[] GetImage_Print(PL_KanbanPrin obj)
        {
            byte[] imageData = null;
            string _strRersult = string.Empty;
            try
            {
                oDbm.Open();
                oDbm.CreateParameters(18);
                oDbm.AddParameters(0, "@TYPE", "GET_PRINT_IMAGE");
                oDbm.AddParameters(1, "@CompanyCode", obj.CompanyCode);
                oDbm.AddParameters(2, "@PlantCode", obj.PlantCode);
                oDbm.AddParameters(3, "@StationNo", obj.StationNo);
                oDbm.AddParameters(4, "@SupplierCode", obj.SupplierCode);
                oDbm.AddParameters(5, "@CustomerCode", obj.CustomerCode);
                oDbm.AddParameters(6, "@SupplierPartNo", obj.SupplierPartNo);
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
                oDbm.AddParameters(17, "@OldBarcode", obj.OldBarcode);
                IDataReader reader = oDbm.ExecuteReader(System.Data.CommandType.StoredProcedure, "PRC_PrintKanban");

                if (reader.Read())
                {
                    imageData = reader["SupplierPartImage"] as byte[];
                }

                //if (DT.Rows.Count > 0)
                //{
                //    _strRersult += Convert.ToString(DT.Rows[0]["SupplierPartImage"].ToString());
                //}
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oDbm.Close();
            }
            return imageData;
        }


        public DataTable DL_ExecuteTask(PL_KanbanPrin obj)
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
                oDbm.AddParameters(17, "@OldBarcode", obj.OldBarcode);
                oDbm.AddParameters(18, "@Grossweight", obj.Grossweight);

                DT = oDbm.ExecuteDataSet(System.Data.CommandType.StoredProcedure, "PRC_PrintKanban").Tables[0];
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
