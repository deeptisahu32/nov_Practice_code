using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UsingFakeTesting
{
    internal class ClientClass
    {
        DbInter d;
        public ClientClass(DbInter m)
        {
            d = m;
        }
        public List<string> AddClient(string s)
        {
            return d.GetData(s);
        }
    }
}
