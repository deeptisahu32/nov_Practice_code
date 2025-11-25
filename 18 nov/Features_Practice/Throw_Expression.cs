using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Features_Practice
{
    internal class Throw_Expression
    {
        public void Throw_Expression_m()
        {
            string s = null;
            //older way
            if (s == null)
                throw new ArgumentException("exp occur");

            // new 
            string result = s ?? throw new ArgumentException("exp occur");
        }
        static void Main(string[] args)
        {
            Throw_Expression throw_Expression = new Throw_Expression();
            throw_Expression.Throw_Expression_m();
        }
        
    }
}
