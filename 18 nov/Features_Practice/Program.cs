using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Features_Practice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /// this objects for Named_Optional Parameter

            /**
            Named_optional_Parameter op=new Named_optional_Parameter();
            op.NamedParameter(20,12);
            **/

            // but instend of directely giving the value to that method 
            //if  we gave the value direct in method like int x=10,int y=12 so i want to again chnage the value 
            //of x then we write like that

            /**
            Named_optional_Parameter op=new Named_optional_Parameter();
            op.NamedParameter(20); // that is Optional parameter
            **/

            // but if i want to change the value of y secind parameter then we have to write y:20

            /**
            Named_optional_Parameter op = new Named_optional_Parameter();
            op.NamedParameter(y:20); // that is Named parameter
            **/

            // for last method

            /**
            Named_optional_Parameter op = new Named_optional_Parameter();
            op.NamedParameter();
            **/

            //// this objects for Co_Contra_Variance

            /**
            Co_Contra_Variance op = new Co_Contra_Variance();
            op.Hello();
            **/

            /// this object for Dynamic



            


        }
    }
}
