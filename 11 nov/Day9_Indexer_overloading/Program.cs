using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day9_Indexer_overloading
{
    public class EmployeeDirectory
    {
        private string[] EmpNames = { "Anil", "Suresh", "Rishi", "Rajat" };
        private int[] EmpIds = { 1, 2, 3, 4 };

        public string this[int index]
        {
            get { return EmpNames[index]; }
            set { EmpNames[index] = value; }
        }

        public string this [string Empid]
        {
            get
            {
                for(int i = 0; i < EmpIds.Length; i++)
                {
                    if (EmpIds[i].ToString() == Empid)
                        return EmpNames[i];
                }
                return "Employee not Found";
            }

        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            EmployeeDirectory empDir = new EmployeeDirectory();
            Console.WriteLine(empDir[1]);
            Console.WriteLine(empDir["1"]);
            Console.ReadLine();
        }
    }
}
