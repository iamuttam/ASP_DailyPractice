using ASPCOREAPPTEST.Models;
using ASPCOREAPPTEST.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ASPCOREAPPTEST.Controllers
{
    //[Route("[controller]")]
    public class HomeController:Controller
    {
        private IEmployeeRepository _employeeRepository;

        public HomeController(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }
       /* [Route("")]       
        [Route("[action]")]
        [Route("~/")]*/
        public ViewResult Index()
        {
            var model= _employeeRepository.GetAllEmployee();
            return View(model);
        }
       // [Route("[action]/{id?}")]
        public ViewResult Details(int? id)
        {
            HomeDetailsViewModel homeDetailsViewModel = new HomeDetailsViewModel() {
                Employee = _employeeRepository.GetEmployee(id??1),
                PageTitle= "Employee Details"
        };
           /* Employee model = _employeeRepository.GetEmployee(2);*/
            /* ViewData["Employee"] = model;
             ViewData["PageTitle"] = "Employe Details";*/
      /*    ViewBag.Employee = model;
            ViewBag.pageTitle = "Employee Details";
            return View();*/
           
            return View(homeDetailsViewModel);
        }
        [HttpGet]
        public ViewResult Create() {
            return View();
        }
        [HttpPost]
        public RedirectToActionResult Create(Employee employee){
           Employee newEmployee= _employeeRepository.Add(employee);
          return  RedirectToAction("details",new { id=newEmployee.Id});
        }
    }
}
