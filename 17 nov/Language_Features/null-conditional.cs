using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace Language_Features
{
    internal class null_conditional
    {
        static void Main(string[] args)
        {

            var students = new Student
            {
                Name = "Deepti",
                Address = new Address { City = "Kanpur" }
            };

            //before

            if (students != null && students.Address != null) // safe
            {
                Console.WriteLine(students.Address.City);
            }

            //after

             // Null - safe print
             Console.WriteLine(students?.Address?.City ?? "City not available");


        }
    }

    internal class Student
    {
        public string Name { get; set; }
        public Address Address { get; set; }
    }

    internal class Address
    {
        public string City { get; set; }
    }

}
