using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day8_Polymorphism
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Func_OverLoading func_OverLoading=new Func_OverLoading();
            func_OverLoading.GetEmployeeInfo(100);
            func_OverLoading.GetEmployeeInfo("Deepti");
            func_OverLoading.GetEmployeeInfo(100, "Deepti");
            func_OverLoading.GetEmployeeInfo("Deepti", 100);
            Console.ReadLine();
        }
    }
}
