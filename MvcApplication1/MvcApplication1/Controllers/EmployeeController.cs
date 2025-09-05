using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MvcApplication1.Models;
namespace MvcApplication1.Controllers
{
    public class EmployeeController : Controller
    {
        // GET: Employee
        public ActionResult Details()
        {
            var employees = from e in empList
                           orderby e.EmployeeId
                           select e;
            return View(employees);
        }
       
        // GET: Employee/Create
        public ActionResult Create(Employee emp)
        {
            try
            {
                empList.Add(emp);
                return RedirectToAction("Details");
            }
            catch
            {
                return View();
            }
        }

        // POST: Employee/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here
                Employee emp = new Employee();
                emp.Name=collection["Name"];
                emp.Gender = collection["Gender"];
                DateTime jDate;
                DateTime.TryParse(collection["DOB"], out jDate);
                emp.JoiningDate = jDate;
                string Age = collection["Age"];
                emp.Age = Int32.Parse(Age);
                empList.Add(emp);
                emp.City = collection["City"];
                return RedirectToAction("Details");
            }
            catch
            {
                return View();
            }
        }

        // GET: Employee/Edit/5
        public ActionResult Edit(int id)
        {
            List<Employee> empList = GetEmployeeList();
            var employee = empList.Single(m=>m.EmployeeId == id);
            return View(employee);
        }

        // POST: Employee/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                var employee = empList.Single(m => m.EmployeeId == id);
                if (TryUpdateModel(employee))
                {
                    //To Do:- database code
                    return RedirectToAction("Details");
                }
                return View(employee);
            }
            catch
            {
                return View();
            }
        }

        // GET: Employee/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Employee/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
        public  List<Employee> GetEmployeeList (){
            return new List<Employee> {
            new Employee{
                EmployeeId=1001,
                Name="Suman",
                Gender="Male",
                JoiningDate=DateTime.Parse(DateTime.Today.ToString()),
                Age=22,
                City="Hyderabad"
            },
             new Employee{
                EmployeeId=1002,
                Name="Sumit",
                Gender="Male",
                JoiningDate=DateTime.Parse(DateTime.Today.ToShortDateString()),
                Age=24,
                City="Bengalore"
            },
              new Employee{
                EmployeeId=1003,
                Name="Saurav",
                Gender="Male",
                JoiningDate=DateTime.Parse(DateTime.Today.ToShortDateString()),
                Age=24,
                City="Pune"
            },
               new Employee{
                EmployeeId=1004,
                Name="Uttm",
                Gender="Male",
                JoiningDate=DateTime.Parse(DateTime.Today.ToShortDateString()),
                Age=22,
                City="Delhi"
            },
            };
        }

        public static List<Employee> empList = new List<Employee>()
        {
            new Employee{
                EmployeeId=1001,
                Name="Suman",
                Gender="Male",
                JoiningDate=DateTime.Parse(DateTime.Today.ToString()),
                Age=22,
                City="Hyderabad"
            },
             new Employee{
                EmployeeId=1002,
                Name="Sumit",
                Gender="Male",
                JoiningDate=DateTime.Parse(DateTime.Today.ToShortDateString()),
                Age=24,
                City="Bengalore"
            },
              new Employee{
                EmployeeId=1003,
                Name="Saurav",
                Gender="Male",
                JoiningDate=DateTime.Parse(DateTime.Today.ToShortDateString()),
                Age=24,
                City="Pune"
            },
               new Employee{
                EmployeeId=1004,
                Name="Uttm",
                Gender="Male",
                JoiningDate=DateTime.Parse(DateTime.Today.ToShortDateString()),
                Age=22,
                City="Delhi"
            },
        };
    }
}
