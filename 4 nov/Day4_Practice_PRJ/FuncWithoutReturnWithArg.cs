using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day4_Practice_PRJ
{
    internal class FuncWithoutReturnWithArg
    {
        static void Main(String[] arg)
        {
            Addition(12, 23);
            //another method to call the function addition

            int x, y;
            Console.WriteLine("Enter a nad b value");
            x = Convert.ToInt32(Console.ReadLine());
            y= Convert.ToInt32(Console.ReadLine());
            Addition(x, y);
            Console.ReadLine();
        }
        static void Addition(int a,int b)
        {
            int result;
            result = a + b;
            Console.WriteLine("Sum of a nad b is :" + result);
        }
    }
}
