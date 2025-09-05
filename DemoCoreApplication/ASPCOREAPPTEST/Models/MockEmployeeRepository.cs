using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ASPCOREAPPTEST.Models
{
    public class MockEmployeeRepository : IEmployeeRepository
    {
        private List<Employee> _employeeList;
        public MockEmployeeRepository()
        {
            _employeeList = new List<Employee>() { 
            new Employee(){ Id=1,Name="Uttam",Department=Dept.HR,Email="uk@u.com"},
             new Employee(){ Id=2,Name="Sonu",Department=Dept.IT,Email="sk@s.com"},
              new Employee(){ Id=3,Name="Mary",Department=Dept.None,Email="mr@m.com"},
               new Employee(){ Id=4,Name="John",Department=Dept.Payroll,Email="jh@j.com"},
                new Employee(){ Id=5,Name="Sam",Department=Dept.IT,Email="sa@s.com"},
            };
        }

        public Employee Add(Employee employee)
        {
           employee.Id= _employeeList.Max(e => e.Id) + 1;
            _employeeList.Add(employee);
            return employee;
        }

        public IEnumerable<Employee> GetAllEmployee()
        {
            return _employeeList;
        }

        public Employee GetEmployee(int Id)
        {
            return _employeeList.FirstOrDefault(e => e.Id == Id);
        }

    }
}
