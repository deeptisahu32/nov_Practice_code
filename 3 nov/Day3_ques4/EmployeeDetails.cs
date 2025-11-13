using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day3_ques4
{
    internal class EmployeeDetails
    {
        //private int empId;
        //private string empName;
        //private int empAge;
        //private string Role;

        //public void AcceptEmployeedetails(int id,string name,int age,string role)
        //{
        //    empId = id;
        //    empName = name;
        //    empAge = age;
        //    Role = role;
        //}
        //public void DisplayEmployeeDetails()
        //{
        //    Console.WriteLine("Employee ID : " + empId);
        //    Console.WriteLine("Employee Name : " + empName);
        //    Console.WriteLine("Employee Age : " + empAge);
        //    Console.WriteLine("Employee role : " + Role);
        //}


        // same above code with named parameter


        //private int empId;
        //private string empName;
        //private int empAge;
        //private string Role;
        //public void AcceptEmployeedetails(int id, string name, int age, string role)
        //{
        //    this.empId = id;
        //    this.empName = name;
        //    this.empAge = age;
        //    this.Role = role;
        //}
        //public void DisplayEmployeeDetails()
        //{
        //    Console.WriteLine("Employee ID : " + empId);
        //    Console.WriteLine("Employee Name : " + empName);
        //    Console.WriteLine("Employee Age : " + empAge);
        //    Console.WriteLine("Employee role : " + Role);
        //}

        // for default parameter

        private int empId;
        private string empName;
        private int empAge;
        private string Role;
        public void AcceptEmployeedetails(int id, string name, int age, string role="Software Engineer")
        {
            this.empId = id;
            this.empName = name;
            this.empAge = age;
            this.Role = role;
        }
        public void DisplayEmployeeDetails()
        {
            Console.WriteLine("Employee ID : " + empId);
            Console.WriteLine("Employee Name : " + empName);
            Console.WriteLine("Employee Age : " + empAge);
            Console.WriteLine("Employee role : " + Role);
        }
    }
}
