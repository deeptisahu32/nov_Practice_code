using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace UsingFakeTesing
{
    public interface DbInter
    {
        List<string> GetData(string d);
    }
    internal class FakeClass:DbInter
    {
        // fake : simplified version of realone
        public List<string>GetData(string d)
        {
            List<string> st = new List<string>()
            {
                "india","usa","uk","canada"
            };
            var result=st.Where(c=>c.Contains(d)).ToList();
            return result;
        }
    }
}
