using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day8_Polymorphism
{
    public class Func_OverLoading
    {
        public void GetEmployeeInfo(int id)
        {
            Console.WriteLine("Employee_id=" + id);
        }
        public void GetEmployeeInfo(string Name)
        {
            Console.WriteLine("Name=" + Name);
        }
        public void GetEmployeeInfo(int id,string Name)
        {
            Console.WriteLine("Employee_id = " + id + "Name = " + Name);
        }
        public void GetEmployeeInfo(string Name,int id)
        {
            Console.WriteLine("Name = " + Name + "Employee_id = " + id);
        }
        
    }
}
