using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Language_Features
{
    internal class NameOfExpression
    {
        public string Name { get; set; }
        public void print()
        {
            Console.WriteLine(nameof(Name));
        }
    }
}
