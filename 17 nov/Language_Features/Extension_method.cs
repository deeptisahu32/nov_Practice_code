using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Language_Features
{
    internal class Extension_method
    {
        static void Main(string[] args)
        {
           
            Extension_method extension_Method = new Extension_method();
            extension_Method.Extension();
        }
        public void Extension()
        {
            //features  :creatign custom method to built in types
            string s = "Hello";
            s.StartsWith("H");
            // we that builtin method startwith but have we method for making uppercase
            // so for that we can create own touppercase method which we can use to know that string in uppercase or not

            // there is 2 condition to making the own method

            //1.class and method is static
            //2.method has to take atleast one parameter

            int i=10;
            Console.WriteLine(i.IsEven());
        }

    }
     
    // creating own method
    static class ownmethod
    {
        public static bool IsEven(this int i)
        {
            return i % 2 == 0;
        }
    }
}
