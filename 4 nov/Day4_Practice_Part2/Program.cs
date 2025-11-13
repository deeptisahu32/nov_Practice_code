using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day4_Practice_Part2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Constructor_Program constructor_Program = new Constructor_Program();
            constructor_Program.DisplayDepartmentInfo();
            

            Constructor_Program constructor_Program1 = new Constructor_Program(101,"HR","Lucknow");
            constructor_Program1.DisplayDepartmentInfo();
            
            Constructor_Program constructor_Program2 = new Constructor_Program(102, "IT", "Chennai");
            constructor_Program2.DisplayDepartmentInfo();

            Constructor_Program constructor_Program3 = new Constructor_Program(constructor_Program2);
            constructor_Program3.DisplayDepartmentInfo();
            Console.ReadLine();

        }
    }
}
