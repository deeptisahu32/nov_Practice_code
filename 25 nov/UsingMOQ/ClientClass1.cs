using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UsingMOQ
{
    internal class ClientClass1
    {
        DbInter d;
        public ClientClass1(DbInter m)
        {
            d = m;
        }
        public List<string> AddClient(string s)
        {
            return d.GetData(s);
        }
    }
}
