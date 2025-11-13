using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace Day6_Prac_StaticClass
{
    static class MathHelper
    {
        public static double pi = 3.14;
        public static int Add(int a,int b)
        {
            return a + b;
        }
        public static int subtract(int a,int b)
        {
            return a - b;
        }
        public static int muplication(int a,int b)
        {
            return a * b;
        }
        public static double devide(int a,int b)
        {
            if (b == 0)
                throw new DivideByZeroException("Denominator can not be 0");
                    return (double)a / b;
        }

    }

    internal class Program
    {
        static void Main(string[] args)
        {
            int a, b;
            int result = MathHelper.Add(10, 4);
            Console.WriteLine("Addition will be :" + result);
            result = MathHelper.subtract(20, 10);
            Console.WriteLine("Subtact will be :" + result);
            result=MathHelper.muplication(20, 10);
            Console.WriteLine("Multiplication will be :" + result);
            a = Convert.ToInt32(Console.ReadLine());
            b = Convert.ToInt32(Console.ReadLine());
            



        }
    }
}
