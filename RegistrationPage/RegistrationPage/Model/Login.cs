using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RegistrationPage.Model
{
    public class Login
    {
        public int id;
        public string Email { get; set; }
        public string Password { get; set; }
        public string EmployeeName { get; internal set; }
    }
}
