using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day4_Practice_PRJ
{
    internal class ParamProgram
    {
        static void Main(String[] arg)
        {
            Console.WriteLine(Sums(10, 20));
            Console.WriteLine(Sums(34, 23, 12, 34));
            Console.ReadLine();
        }
        static int Sums(params int[] nums)
        {
            int sum = 0;
            foreach(int i in nums)
            {
                sum += i;
            }
            return sum;
        }
    }
}
