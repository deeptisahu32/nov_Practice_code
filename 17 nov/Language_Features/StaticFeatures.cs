using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;
using static System.Math;

namespace Language_Features
{
    internal class StaticFeatures
    {
        // before
        /**
        static void Main()
        {
            Console.WriteLine(Math.Sqrt(25));
        }
        **/

        // After
        static void Main()
        {
            WriteLine(Sqrt(25));//no need for class
        }
    }
}
