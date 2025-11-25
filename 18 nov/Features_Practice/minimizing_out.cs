using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Features_Practice
{
    internal class minimizing_out
    {
        // we for converting the string to integer alwasys use convert.ToInt or for converting the double 
        //but using parse we didn't need to use convert

        public void parsemethod()
        {
            //int.parse => string to int
            //double.parse=> string to double
            //int x;
            var res=int.TryParse(Console.ReadLine(), out int x);
            if (res == true)
                Console.WriteLine("you have entered " + x);
            else
                Console.WriteLine("Convertion failed");
           
        }
        static void Main(string[] args)
        {
            minimizing_out m = new minimizing_out();
            m.parsemethod();
        }
    }
    
}
