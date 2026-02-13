using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApi.Models
{
  
    public class Box_Detail
    {
       

        public string INVOICE_NO { get; set; }

        public string DELIVERY_NO { get; set; }

       
        public string BD_ID { get; set; }

        public string INVH_ID { get; set; }

        public string ITEM_CODE { get; set; }

        public string BOX_NO { get; set; }

        public int ITEM_QTY { get; set; }

        public int SQTY { get; set; }

       
        public string LOCATION { get; set; }
    }

}