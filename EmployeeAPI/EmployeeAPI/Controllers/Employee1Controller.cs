using EmployeeAPI.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;

namespace EmployeeAPI.Controllers
{
    [Route("[controller]")]

    [EnableCors("*", "*", "*")]
    public class Employee1Controller : ApiController
    {
       
        public List<Employees> Get()
        {
            using (var context = new EmployeeContext())
            {
                var empList = context.Employees.ToList();
                return empList;
            }
        }
    }
}
