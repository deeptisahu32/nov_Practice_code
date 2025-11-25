using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Language_Features
{
    internal partial class mypartialclass1
    {
        public void AddToDataBase() { }
        public void SubtractToData() { }
        public void MultiplyToDataBase() { }
        public void DivideToDataBase() { }

        public void partialDemo()
        {
            mypartialclass1 ob=new mypartialclass1();
            ob.AddToFile();
            ob.RemoveFromFile();
            ob.AddToFile();
        }

    }
}
