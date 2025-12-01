using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StubTesting
{
    internal class StubClass:Imath
    {
        public string Add(int x, int y)
        {
            return "the sum is 30";
        }
    }
}
