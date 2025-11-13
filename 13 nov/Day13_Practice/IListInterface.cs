using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day13_Practice
{
    public class Employee 
    { 
        public int EmpId { get; set; } 
        public string Name { get; set; } 
    }
   
    internal class IListInterface
    {
        static void Main()
        {
            IList<Employee> employees = new List<Employee>();
            employees.Add(new Employee { EmpId = 101, Name = "Arun" }); 
            employees.Add(new Employee { EmpId = 102, Name = "Kumar" }); 
            employees.Add(new Employee { EmpId = 103, Name = "Priya" });

            Console.WriteLine("Employees (Original Order):"); 
            foreach (var e in employees)

                Console.WriteLine($"{e.EmpId} - {e.Name}");
            employees.Insert(1, new Employee { EmpId = 104, Name = "Meena" });
            Console.WriteLine("\nAfter Insert:"); 

            foreach (var e in employees) 
                Console.WriteLine($"{e.EmpId} - {e.Name}");
            employees.RemoveAt(0);
            Console.WriteLine("\nAfter RemoveAt(0):"); 

            foreach (var e in employees)
                Console.WriteLine($"{e.EmpId} - {e.Name}");
        }
    }
}
