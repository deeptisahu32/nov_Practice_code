using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StubTesting
{
    public  class ClientClass
    {
        Imath math;
        public ClientClass(Imath m)
        {
            math = m;
        }
        public string AddClient(int x,int y)
        {
            return math.Add(x, y);
        }
    }
}
