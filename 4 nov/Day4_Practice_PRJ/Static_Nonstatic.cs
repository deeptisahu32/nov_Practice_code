using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day4_Practice_PRJ
{
    internal class Static_Nonstatic
    {
        static int x;
        int y;
        void NonStaticMethod()
        {
            Console.WriteLine("Non Static Function");
        }
        static void staticMethod()
        {
            Console.WriteLine("Static Function");
        }
        static void Main(String[] arg)
        {
            x = 900;
            Static_Nonstatic static_nonstatic = new Static_Nonstatic();
            static_nonstatic.y = 200;
            Console.WriteLine("Static variable accessing without object" + x);
            Console.WriteLine("Non Static variable accessing with object " + static_nonstatic.y);
            static_nonstatic.NonStaticMethod();
            Console.ReadLine();
        }
    }
}
