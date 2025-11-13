using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day5_Practice
{
    class PersonDetails
    {
        string Name;
        int age;
        string Location;

        public void getPersonDetails()
        {
            Console.WriteLine("Enter the Person Details ;");
            Console.WriteLine("    ");
            Console.WriteLine("Enter the Person Name :");
            Name = Console.ReadLine();
            Console.WriteLine("Enter the Person age :");
            age = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Person Location :");
            Location = Console.ReadLine();
        }

        public void DisplayPersonDetails()
        {
            Console.WriteLine("Diplaying Person Details :");
            Console.WriteLine($"Name : {Name}");
            Console.WriteLine($"Age : { age}");
            Console.WriteLine($"Location : {Location}");

        }
    }

    class Employee:PersonDetails
    {
        int EmployeeId;
        string EmployeeName;
        string EmployeeRole;
        double Salary;

        public void getEmployeeDetails()
        {
            Console.WriteLine("Enter Employee Details :");
            Console.WriteLine(" ");
            Console.WriteLine("Enter EmployeeId :");
            EmployeeId = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter EmployeeName :");
            EmployeeName = Console.ReadLine();
            Console.WriteLine("Enter EmployeeRole :");
            EmployeeRole = Console.ReadLine();
            Console.WriteLine("Enter Employee Salary");
            Salary = Convert.ToDouble(Console.ReadLine());

            //DisplayEmployeeDetails();  // if in below method we are taking as public so we have to call in the public method
        }

        public void DisplayEmployeeDetails()
        {
            Console.WriteLine("Employee Details ---------");
            Console.WriteLine($" Id : {EmployeeId}\n Name : {EmployeeName}\n Role : {EmployeeRole}\n Salary : {Salary}");
        }


    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee emp = new Employee();
            emp.getEmployeeDetails();
            emp.DisplayEmployeeDetails();

            emp.getPersonDetails();
            emp.DisplayPersonDetails();
            Console.ReadLine();
        }
    }
}
