using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day4_Practice_PRJ
{
    internal class FuncWithoutReturnWithoutArg
    {
        static void Main(string[] args)
        {
            Addition();
            Console.ReadLine();
        }
        //Function without return and without arguments

        static void Addition() {
        int x, y, sum;
        Console.WriteLine("Enter num1 :");
            x = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter num2 :");
            y = Convert.ToInt32(Console.ReadLine());
            sum = x + y;
            Console.WriteLine("Sum of x and y is :" + sum);
        }
    }
}
