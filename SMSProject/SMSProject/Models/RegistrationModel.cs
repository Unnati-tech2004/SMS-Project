using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SMSProject.Models
{
    public class RegistrationModel
    {
        public string name { get; set; }
        public string email { get; set; }
        public string password { get; set; }
        public string c_password { get; set; }
        public DateTime dob { get; set; }
        public string gender { get; set; }
        public string college { get; set; }
        public string course { get; set; }
        public string year { get; set; }
        public string address { get; set; }
    }
}