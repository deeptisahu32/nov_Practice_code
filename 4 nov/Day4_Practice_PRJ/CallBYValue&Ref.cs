using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day4_Practice_PRJ
{
    internal class CallBYValue_Ref
    {
     static void Main(String[] arg)
        {
            int a, b;
            a = 10; b = 20;
            Console.WriteLine("\n calling By Value ");
            Console.WriteLine("Value of A before calling method value " + a);
            methodvalue(a);
            Console.WriteLine("After calling methodvalue A value " + a);

            Console.WriteLine("\n\n calling By refrence ");
            Console.WriteLine("value of B before calling methodRef " + a);
            methodref(ref b);
            Console.WriteLine("After calling methodRef B value " + b);
        }
        static void methodvalue(int a)
        {
            a = a + 10;
            Console.WriteLine("Value of A in methodvalue " + a);
        }
        static void methodref(ref int b)
        {
            b = b + 10;
            Console.WriteLine("Value of B in method Ref " + b);
        }
    }
}
