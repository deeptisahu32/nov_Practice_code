using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Day4_Practice_Part2
{
    internal class Constructor_Program
    {
        int departmentId;
        String departmentName, deptLocation;

        static Constructor_Program()
        {
            Console.WriteLine("Static Constructer \n");
        }

        // default constructer or Parameterless constructor

        public Constructor_Program()
        {
            Console.WriteLine("This is Default and Parameterless Constructer");
            departmentId = 100;
            departmentName = "Unknown";
            deptLocation = "Unknown";
        }
        public Constructor_Program(int id,string Name,string location)
        {
            Console.WriteLine("Parameterised Constructr called ");
            this.departmentId = id;
            this.departmentName = Name;
            this.deptLocation = location;
        }

        public Constructor_Program(Constructor_Program constructor_Program)
        {
            Console.WriteLine("Copy Constructor Called");
            this.departmentId = 104;
            this.departmentName = "ITSG";
            this.deptLocation = constructor_Program.deptLocation;

        }
        public void getDepartmentInfo()
        {
            Console.WriteLine("Enter the DepartmentId");
            departmentId = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the DepartmentName");
            departmentName = Console.ReadLine();
            Console.WriteLine("Department Location");
            deptLocation = Console.ReadLine();
        }
            public void DisplayDepartmentInfo()
            {
            Console.WriteLine("Department Details");
            Console.WriteLine("Dept Id " + departmentId);
            Console.WriteLine("Dept Name " + departmentName);
            Console.WriteLine("Dept Loc " + deptLocation);
            }
        
    }
}
