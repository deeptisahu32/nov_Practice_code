using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day9_Indexer_overloading
{
    internal class Exceptionhandling_2
    {
        public static void MethodDivide()
        {
            try
            {
                int x, y, z;
                Console.WriteLine("Enter two numbers");
                x = Convert.ToInt32(Console.ReadLine());
                y = Convert.ToInt32(Console.ReadLine());
                z = x / y;
                Console.WriteLine($"Result : {z}");
            }
            catch (DivideByZeroException Ex1)
            {
                throw new Exception($"Exception occur when divide by 0{Ex1.Message}\n Source:{Ex1.Source}");
            }
            catch (Exception Ex2)
            {
                throw new Exception(Ex2.Message);
            }
            finally
            {
                Console.WriteLine("End Program");
            }
        }
        static void Main(string[] args)
        {
            try
            {
                MethodDivide();
            }
            catch (Exception Ex2)
            {
                Console.WriteLine($"Exception caught in main : {Ex2.Message}"); 
            }
            Console.ReadLine();
        }
    }
}
