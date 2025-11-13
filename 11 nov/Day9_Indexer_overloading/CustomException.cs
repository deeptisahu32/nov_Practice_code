using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day9_Indexer_overloading
{
    internal class CustomException
    {
        static void Main(string[] args)
        {
            int age;
            Console.WriteLine("Enter the age");
            age = Convert.ToInt32(Console.ReadLine());
            try
            {
                if (age < 21 || age > 80)
                    throw new AgeException(age);
                else
                {
                    Console.WriteLine("Valid Age");
                }
            }
            catch(AgeException Ex2)
            {
                Console.WriteLine(Ex2.ToString());
            }
            catch(Exception Ex2)
            {
                Console.WriteLine(Ex2.Message);
            }
            Console.ReadLine();
        }
    }
}
