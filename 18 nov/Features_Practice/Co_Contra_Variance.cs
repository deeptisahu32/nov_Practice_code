using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Features_Practice
{
    // object is always base type and string is derived type
    internal class Co_Contra_Variance
    {
        // on this we use delegates 

        public delegate object mydelegate();//base type
        public delegate void mydelegate2(string str);// derived type
        public object mymethod()
        {
            return "Hello";
        }

        
        public string  CoV() // derived type
        {
            // in CoVarience we can use derived type instead of a base type
            return "Hi";
        }
        public void ConV(object st) //base type
        {
            // in CortVarience we can use base type instead of derived type
            Console.WriteLine("Hello");
        }
        public void Hello()
        {
            mydelegate d = CoV;
            Console.WriteLine(d());

            mydelegate2 d2 = ConV;
            d2("Hi");
        }
    }
}
