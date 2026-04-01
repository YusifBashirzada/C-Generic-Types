using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course.Models
{
    public class Teacher
    {
        public int id { get; set; }
        public string username { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
        public string departmentName { get; set; }
        public string subject { get; set; }
        public string birthdate { get; set; }
        public string address { get; set; }
        public int phoneNumber { get; set; }
        public string email { get; set; }
        public string password { get; set; }
    }
}
