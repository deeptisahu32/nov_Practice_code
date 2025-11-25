using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Features_Practice
{
    internal class Pattern_Matching
    {
        public void Pattern_Method()
        {
            //for avoiding type casting

            /**
            object shape = "Circle";
            Console.WriteLine(shape.GetType().Name);
            switch (shape.GetType().Name)
            {
                case "Int32":
                    int n = (int)shape; //explicit cast
                    if (n > 0)
                        Console.WriteLine("Positive number");
                    else
                        Console.WriteLine("Unknown");
                    break;
                case "String":
                    string s=(string)shape; //explicit cast
                    if(s=="Circle")
                        Console.WriteLine("it is circle");
                    else
                        Console.WriteLine("Unknown");
                    break;
                default:
                    Console.WriteLine("Unknown");
                    break;
            }
            **/

            // second way which more easier than that above code

            /**
            object shape = 200;
            switch(shape)
            {
                case int n when n > 0:
                    Console.WriteLine("It is a number");
                    break;
                case string s when s == "Circle":
                    Console.WriteLine("it is a shape");
                    break;
                default:
                    Console.WriteLine("Unknown");
                    break;
            }
            **/

            // next example which is more easier

            // that below code will be valid only 8.0 version
            /**
            int marks = 32;
            string result = marks switch
            {
                >= 90 => "Excelent",
                >= 75 => "Good",
                >= 50 => "Average",
                _ => "Fail"

            };
            Console.WriteLine(result);
            **/
        }
        static void Main(string[] args)
        {
            Pattern_Matching pattern_Matching = new Pattern_Matching();
            pattern_Matching.Pattern_Method();
        }
    }
    
}
