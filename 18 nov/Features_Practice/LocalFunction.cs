using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Features_Practice
{
    internal class LocalFunction
    {
        public string nested_function(int x) // parent function
        {
            // funcion inside function (nested function)

            string greatest(int x) //child function
            {
                if (x > 10)
                    return "x is greater than 10";
                else
                    return "x is not";

            }
            return greatest(x);
        }
        static void Main(string[] args)
        {
            LocalFunction f = new LocalFunction();
            Console.WriteLine(f.nested_function(20));
        }
    }
}
