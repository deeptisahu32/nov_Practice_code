using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Language_Features
{
    internal class Automatic_Property
    {
        static void Main(string[] args)
        {
            Automatic_Property automatic_Property = new Automatic_Property();
            automatic_Property.propertyDemo();
        }
        public void propertyDemo()
        {
            /**
            Employee employee = new Employee();
            employee.EmployeeCode = 1;
            employee.EmployeeName="Test";
            **/

            /**
            Employee1 employee1 = new Employee1();
            employee1.EmployeeCode = 2;
            employee1.EmployeeName = "Test";
            **/

            //best way to intialize property
            Employee1 employee1 = new Employee1() { EmployeeCode = 1, EmployeeName = "Deepti" };
            Console.WriteLine($"{employee1.EmployeeCode},{employee1.EmployeeName}");
        }
    }
    class Employee
    {
        private int Emp_Code;
        private string Emp_Name;
        public int EmployeeCode
        {
            get { return Emp_Code; }
            set { Emp_Code = value; }
        }
        public string EmployeeName
        {
            get { return Emp_Name; }
            set { Emp_Name = value; }
        }
    }
    class Employee1
    {
       
        public int EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
    }
}
