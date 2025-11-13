using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day13_Practice
{
    public delegate string SampleFunctionDelegate(int x, int y);
    internal class FuncDelegateCode
    {
        static void Main(string[] args)
        {
            //Ex 1

            SampleFunctionDelegate sampleFunctionDelegate = Add;
            string result = sampleFunctionDelegate(10, 20);
            Console.WriteLine("Result :" +result);

            //Example Function 2 for same result

            Func<int, int, string> funcDelegate = Add;
            string result1 = funcDelegate(23, 12);
            Console.WriteLine("Result :" + result1);

            // Example 3 function delelgate with anonymos method

            Func<int, string> funcDel = delegate (int a)
            {
                return "Hii " + a.ToString();
            };
            Console.WriteLine($"Function Delegate with Anonumos method : {funcDel(50)}");

            //Ex 4Function delelagte with lambda function

            Func<int, string> funcDelLambda = a => "Hello from Lambda " + (a).ToString();
            Console.WriteLine("\n Function with Lambda Expression " + funcDelLambda(75));
            Console.ReadLine();
        }

           public static string Add(int a,int b)
        {
            return(a+b).ToString();
        }
               
    }
}
