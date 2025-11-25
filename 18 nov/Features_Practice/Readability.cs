using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Features_Practice
{
    internal class Readability
    {
        public void Readability1()
        {
            int x = 100000000;
            // for reading this is difficult in normal way we can use comma for more clearification but here is not valid
            // so for that to place of comma we can use underscore 
            //int y=1000,000;   //not valid
            int y = 100_0000_0;
            Console.WriteLine(x+y);
        }
        static void Main(string[] args)
        {

        }
    }
}
