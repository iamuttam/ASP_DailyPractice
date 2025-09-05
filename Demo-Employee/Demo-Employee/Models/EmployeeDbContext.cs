using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace Demo_Employee.Models
{
    public class EmployeeDbContext:DbContext
    {
        public DbSet<Employee> Employees{ get; set; }
    }
}