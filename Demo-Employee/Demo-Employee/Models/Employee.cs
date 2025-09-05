using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Demo_Employee.Models
{
    [Table("Employee")]
    public class Employee
    {
        public int id { get; set; }
        public string name { get; set; }
        public int sal { get; set; }
        public int age { get; set; }
    }
}