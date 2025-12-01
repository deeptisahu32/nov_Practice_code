using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StubTesting
{
    public interface Imath
    {
        string Add(int x, int y);
    }
    internal class RealClass:Imath
    {
        public string Add(int x,int y)
        {
            return "the sum is " + (x + y);
        }
    }
}
