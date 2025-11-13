using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day4_Practice_PRJ
{
    internal class FuncWithReturnWithArg
    {
        static void Main(string[] args)
        {
            
            int x, y;
            Console.WriteLine("Enter a nad b value");
            x = Convert.ToInt32(Console.ReadLine());
            y = Convert.ToInt32(Console.ReadLine());
            int sum = Addition(x, y);
            Console.WriteLine(sum);
            
        }
        static int Addition(int a,int b)
        {
            int result;
            result = a + b;
            return result;
        }
    }
}
