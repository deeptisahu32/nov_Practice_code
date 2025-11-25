using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Features_Practice
{
    internal class Dynamic_Typing
    {
        // in var we have many drawback so for solving these drawbacks we can use Dynamic

        // var => varient 

        public void Dynamic1()
        {
            /**
            var a = 10; //datatype is checked at compiletime
            var b = "Hello";
            var c = 1.4;
            **/

            //var d = a * b; //not allowes

            //var cannot decalre globally
            //multiple var variable we can not allowed in one line single line
            //int p, q, r;
            //var p, q, r; // not allowed

            // in var we have to assign the value

            //int i;
            //var i; // not allowed
            
            /**
            dynamic m = 10; // datatype is checked at Run time
            dynamic n = "hi";
            dynamic o = 10;
            dynamic p = m * n;//allowed
            **/
            //m = "Hello"; // same variable from dynamic its valid for another datatype value
            //a = "hi"; // in  var ,this not valid

            // through dynamic i can assign value in method parameter
           



        }
    }
}
