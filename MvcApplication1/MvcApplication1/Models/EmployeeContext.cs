using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace MvcApplication1.Models
{
    public class EmployeeContext:DbContext
    {
        public DbSet<Employee> Employee { get; set; }
    }
}