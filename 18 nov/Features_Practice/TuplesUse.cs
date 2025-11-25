using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Features_Practice
{
    internal class TuplesUse
    {
        public (int,string) TupleMethod()
        {
            // till now for returning multiple value we used out,arrays,collection,class objects
            //but now we can use tuple 
            int id = 10;
            string name = "Deepti";
            return (id,name);
        }
        static void Main(string[] args)
        {
            TuplesUse tuplesUse = new TuplesUse();
            tuplesUse.TupleMethod();
        }
    }
}
