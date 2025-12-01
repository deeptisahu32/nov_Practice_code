using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Language_Features
{

     class Auto_Property
    {
        // using constructor
        public string Name { get; set; }

        public Auto_Property()
        {
            Name = "Unknown";
        }

        // without constructor
        public string Names { get; set; } = "Unknown";


        static void Main(string[] args)
        {
           
        }
    }
}
