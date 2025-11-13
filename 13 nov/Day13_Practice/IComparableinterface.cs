using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day13_Practice
{
    public class InfiniteEmployee : IComparable<InfiniteEmployee>
    {
        public int Empid { get; set; }
        public string Name { get; set; }
        public decimal Salary {  get; set; }
        public int Age {  get; set; }
        public string Location {  get; set; }

        public int CompareTo(InfiniteEmployee other)
        {
            throw new NotImplementedException();
        }
    }
    internal class IComparableinterface
    {
        static void Main (string[] args)
        {
            List<InfiniteEmployee>infiniteEmployees=new List<InfiniteEmployee>();
            infiniteEmployees.Add(new InfiniteEmployee { Empid = 1807012, Name = "Deepti Sahu", Salary = 21000, Age = 23, Location = "Chennai" });
            infiniteEmployees.Add(new InfiniteEmployee { Empid = 1807018, Name = "Kanishka Chandran", Salary = 37500, Age = 20, Location = "Hyderabad" });
            infiniteEmployees.Add(new InfiniteEmployee { Empid = 1807023, Name = "Deepalakshmi", Salary = 60000, Age = 21, Location = "Hyderabad" });
            infiniteEmployees.Add(new InfiniteEmployee { Empid = 1807001, Name = "Humera", Salary = 21000, Age = 24, Location = "Bangalore" });

            Console.WriteLine("Employee details is here");
            foreach(var emp in infiniteEmployees)
            {
                Console.WriteLine($"Empid :{emp.Empid},Name:{emp.Name},Salary:{emp.Salary},Age:{emp.Age},Location:{emp.Location}");
            }

            infiniteEmployees.Sort();
            Console.WriteLine("Employee salary after sort");
            foreach (var emp in infiniteEmployees)
            {
                Console.WriteLine($"Empid :{emp.Empid},Name:{emp.Name},Salary:{emp.Salary},Age:{emp.Age},Location:{emp.Location}");
            }
        }
    }
}
