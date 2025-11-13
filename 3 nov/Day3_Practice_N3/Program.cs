using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day3_Practice_N3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int[] newarray = new int[6];
            Console.WriteLine($"Enter {newarray.Length} number:");

            // now we will apply for loop

            for (int i=0; i < newarray.Length; i++)
            {
                newarray[i] = Convert.ToInt32(Console.ReadLine());
            }
            Console.WriteLine("\n Array Element are : \n");
            foreach(var item in newarray)
            {
                Console.WriteLine(item);
            }
            Console.ReadLine();
        }
    }
}
