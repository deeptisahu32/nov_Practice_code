using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day4_Practice_PRJ
{
    internal class FuncWithReturnWithoutArg
    {
        // Function with return without arguments 
        static void Main(String[] arg)
        {
            Console.WriteLine("Function with return without arg:");
            int result=Addition();
            Console.WriteLine(result);
        }
        static int Addition()
        {
            int x, y, sum;
            Console.WriteLine("Enter the num1 :");
            x = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the num2 :");
            y = Convert.ToInt32(Console.ReadLine());
            sum = x + y;
            return sum;
        }
    }
}
