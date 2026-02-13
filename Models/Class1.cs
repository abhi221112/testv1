using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApi.Models
{
    

        public class ResponseModel
        {
            public string Message { set; get; }
            public bool Status { set; get; }
            public Student data { set; get; }
        }
        public class Student
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public string Address { get; set; }
            public string Email { get; set; }
        }  


   
}