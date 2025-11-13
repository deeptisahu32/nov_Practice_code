using System;
using System.Collections.Generic;
using System.Linq;

namespace Day6_Prac2
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string Gender { get; set; }
    }

    internal class EmployeeListIndex
    {
        List<Employee> employeelist = new List<Employee>
        {
            new Employee() { EmployeeId = 1, EmployeeName = "Deepti", Gender = "Female" },
            new Employee() { EmployeeId = 2, EmployeeName = "Rishi", Gender = "Male" },
            new Employee() { EmployeeId = 3, EmployeeName = "Rajat", Gender = "Male" }
        };

        public string this[int empid]
        {
            get
            {
                return employeelist.FirstOrDefault(e => e.EmployeeId == empid)?.EmployeeName;
            }
            set
            {
                var employee = employeelist.FirstOrDefault(e => e.EmployeeId == empid);
                if (employee != null)
                {
                    employee.EmployeeName = value;
                }
            }
        }
    }
}