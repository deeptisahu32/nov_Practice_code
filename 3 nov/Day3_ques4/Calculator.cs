using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day3_ques4
{
    internal class Calculator
    {
        //public void Add(int x,int y)
        //{
        //    Console.WriteLine(x + y);
        //}
        //public void Sub(int x,int y)
        //{
        //    Console.WriteLine(x - y);
        //}
        //public void Mul(int x,int y)
        //{
        //    Console.WriteLine(x * y);
        //}

        // code with return

        //public int Add(int x,int y)
        //{
        //    return x + y;
        //}
        //public int Sub(int x,int y)
        //{
        //    return x - y;

        //}
        //public int Mul(int x,int y)
        //{
        //    return x * y;
        //}


       // with out 

        public void Calculate(int num1,int num2,out int Add,out int Subtract,out int Product,out int Division)
        {
            Add = num1 + num2;
            Subtract = num1 - num2;
            Product = num1 * num2;
            Division = num1 / num2;
        }
        public int Add(int a,int b)
        {
            int sum = a + b;
            int diffrence = a - b;
            return sum;
        }
        public void Subtract(int a,int b)
        {
            Console.WriteLine("Diffrence=" + (a - b));
        }
    }
}
