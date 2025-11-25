using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject3
{
    internal class mathproject3
    {

        // in this testing we are creating class in same project

        public int Add(int a, int b)
        {
            int c = a + b;
            return c;
        }
        public int Mul(int a, int b)
        {
            int c = a * b;
            return c;
        }
        public int Sub(int a, int b)
        {
            int c = a - b;
            return c;
        }
        public int Database(int a, int b)
        {
            return 20;
        }

        public int FileHandling(int a, int b)
        {
            return 10;
        }
    }
}
