using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Day3_ques4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // this is for calculator

            //int x, y;
            //Calculator calculator = new Calculator();
            //Console.WriteLine("Enter number 1: ");
            //x = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Enter number 2:");
            //y = Convert.ToInt32(Console.ReadLine());
            //calculator.Add(x, y);
            //calculator.Sub(x, y);
            //calculator.Mul(x, y);
            //Console.ReadLine();

            // same above code for return type of 

            //Calculator calculator = new Calculator();
            //Console.WriteLine("Enter number 1: ");
            //int x = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Enter number 2:");
            //int y = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine(calculator.Add(x, y));
            //Console.WriteLine(calculator.Sub(x, y));
            //Console.WriteLine(calculator.Mul(x, y));
            //Console.ReadLine();



            // This is for Employee


            //EmployeeDetails employeeDetails = new EmployeeDetails();
            //employeeDetails.AcceptEmployeedetails(1, "Deepti", 23, "SoftWare Engineer");
            //employeeDetails.DisplayEmployeeDetails();

            //EmployeeDetails employeeDetails1 = new EmployeeDetails();
            //employeeDetails1.AcceptEmployeedetails(2, "Rishi", 22, "QA");
            //employeeDetails1.DisplayEmployeeDetails();

            // code with named parameter

            //EmployeeDetails employee = new EmployeeDetails();
            //int empId;
            //string empName;
            //int empage;
            //string Role;
            //Console.WriteLine("Enter the Employee_ID,Name,Age,Role");
            //empId = Convert.ToInt32(Console.ReadLine());
            //empName=Console.ReadLine();
            //empage = Convert.ToInt32(Console.ReadLine());
            //Role = Console.ReadLine();

            //employee.AcceptEmployeedetails(id: empId, name: empName, age: empage, role: Role);
            //employee.DisplayEmployeeDetails();


            // code with out

            //Calculator calculator = new Calculator();
            //calculator.Calculate(20, 10, out int Add, out int Subtract, out int Product, out int Division);
            //Console.WriteLine($"Sum={Add}\n Diff={Subtract}\n Mul={Product}\n Division={Division}");
            //Console.ReadLine();


            // Default parameter

            EmployeeDetails employeeDetails = new EmployeeDetails();
            employeeDetails.AcceptEmployeedetails(1, "Deepti", 23);
            employeeDetails.DisplayEmployeeDetails();

            EmployeeDetails employeeDetails1 = new EmployeeDetails();
            employeeDetails1.AcceptEmployeedetails(2, "Rishi", 22, "QA");
            employeeDetails1.DisplayEmployeeDetails();

        }
    }
}
