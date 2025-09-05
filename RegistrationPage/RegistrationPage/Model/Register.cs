using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace RegistrationPage.Model
{
    public class Register
    {
        [Key]
        public int Id { get; set; }
        [Column(TypeName="nvarchar(100)")]
        public string EmployeeName { get; set; }
        [Column(TypeName = "nvarchar(100)")]
        public string Email { get; set; }
        [Column(TypeName = "nvarchar(20)")]
        public string Password { get; set; }
        [Column(TypeName = "nvarchar(70)")]
        public string City { get; set; }
        [Column(TypeName = "nvarchar(100)")]
        public string Department { get; set; }
    }
}
