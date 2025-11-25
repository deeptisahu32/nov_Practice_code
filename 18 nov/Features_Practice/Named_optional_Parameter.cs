using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace Features_Practice
{
    internal class Named_optional_Parameter
    {
        //public void NamedParameter(int x,int y)
        //{
        //    int result = x + y;
        //    WriteLine($"Sum is : {result}");
        //}

        public void NamedParameter(int x=10,int y = 12)
        {
            int result = x + y;
            WriteLine(result);
        }

        // now after named and optional paramter next one if we make same method with diffrent output then which one will execute

        public void Namedparameter()
        {
            WriteLine("Next");
        }
    }
}
