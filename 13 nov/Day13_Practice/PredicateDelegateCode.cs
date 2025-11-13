using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day13_Practice
{
    public class Employees
    {
        public int EmpId { get; set; }
        public string Name { get; set; }
        public int Experience { get; set; }
    }
    internal class PredicateDelegateCode
    {
        static void Main(string[] args)
        {

            List<Employees> employees = new List<Employees>()
            {
                new Employees    { EmpId=101, Name="Alice", Experience=5},
                new Employees    { EmpId=102, Name="Bob", Experience=3},
                new Employees   { EmpId=103, Name="Charlie", Experience=7},
                new Employees    { EmpId=104, Name="David", Experience=2},
                    new Employees    { EmpId=105, Name="Eve", Experience=4}
            };
            Predicate<Employees> IsEligble = emp => emp.Experience >= 3;

            var eleigibleEmployees = employees.FindAll(IsEligble);

            foreach (var emp in eleigibleEmployees)
            {
                Console.WriteLine($"EmpId: {emp.EmpId}, Name: {emp.Name}, Experience: {emp.Experience} years");
            }

            Console.ReadLine();
        }
    }
}
