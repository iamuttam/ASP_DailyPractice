using Demo_Employee.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Demo_Employee.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public ActionResult Index()
        {
            EmployeeDbContext employeeDbContext = new EmployeeDbContext();
            List<Employee> employee = employeeDbContext.Employees.ToList();
            return View(employee);
        }
        public ActionResult Details(int id)
        {
            EmployeeDbContext employeeDbContext = new EmployeeDbContext();
            Employee employee=employeeDbContext.Employees.Single(emp => emp.id == id);
            return View(employee);
        }
    }
}