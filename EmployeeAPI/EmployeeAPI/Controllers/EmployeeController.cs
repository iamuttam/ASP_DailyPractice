using EmployeeAPI.Model;

using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;

namespace EmployeeAPI.Controllers
{
    [Route("[controller]")]
    
    [EnableCors("*","*","*")]
    public class EmployeeController : ApiController
    {
       /* public List<Employee> GetAll()
        {
            List<Employee> empList = new List<Employee>
            {
                new Employee{Id=1001,Name="Uttam",Location="Bengalore" ,Salary="25000" },
                new Employee{Id=1002,Name="Gautam",Location="Hyderabad" ,Salary="35000" },
                new Employee{Id=1003,Name="Sonu",Location="London" ,Salary="32000" },
                new Employee{Id=1004,Name="Sumit",Location="America" ,Salary="25000" },
                new Employee{Id=1005,Name="Gupta",Location="Punjab" ,Salary="32000" },
                new Employee{Id=1006,Name="Sinha",Location="Bengalore" ,Salary="22000" },
                new Employee{Id=1007,Name="Singh",Location="kolkatta" ,Salary="22000" },
                new Employee{Id=1008,Name="Suman",Location="Lucknow" ,Salary="20000" }
            };
            return empList;
        }*/

    }
}
