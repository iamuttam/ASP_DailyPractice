using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class SampleViewController : Controller
    {
        // GET: SampleViewController
        public ActionResult SampleView()
        {
            ViewBag.CurrentDateAndTime = DateTime.Now;
            ViewBag.Countries = new List<String>() { 
            "India",
            "Australia",
            "US",
            "Canada"
            };

            var student = new Student
            {
                Name="Uttam",
                Age=24,
                Gender="Male"
            };
            // ViewData["std"]= student;
            ViewBag.std = student;
            return View();
        }        
    }
}
