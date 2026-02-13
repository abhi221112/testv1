using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebApi.PL
{
    public class PL_KanbanPrin
    {
        public string DbType { get; set; }
        public string CompanyCode { get; set; }
        public string CreatedBy { get; set; }
        public string PlantCode { get; set; }
        public string StationNo { get; set; }
        public string SupplierCode { get; set; }
        public string CustomerCode { get; set; }
        public string SupplierPartNo { get; set; }
        public string PartNo { get; set; }
        public string LotNo1 { get; set; }
        public string LotNo2 { get; set; }
        public string TagType { get; set; }
        public decimal Weight { get; set; }
        public int Qty { get; set; }
        public bool IsMixedLot { get; set; }
        public string RunningSNNo { get; set; }
        public string RM_Material { get; set; }
        public string Barcode { get; set; }
        public string SupplierPartName { get; set; }
        public string SupplierPartLotSize { get; set; }
        public string PartName { get; set; }
        public string SupplierPartWeight { get; set; }
        public string BinQty { get; set; }
        public string SupplierName { get; set; }
        public string Traceability { get; set; }
        public string CustomerName { get; set; }
        public string TagTypeA { get; set; }
        public string PrintDate { get; set; }
        public string SERIAL_NO { get; set; }
        public string CustomerPartName { get; set; }
        public string OldBarcode { get; set; }
        public string Grossweight { get; set; }
    }
}
