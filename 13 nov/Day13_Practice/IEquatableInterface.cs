using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day13_Practice
{
    public class Customer : IEquatable<Customer> 
    { 
        public int CustomerId { get; set; } 
        public string Name { get; set; } 
        public bool Equals(Customer other) 
        { 
            if (other == null) 
                return false; 
            return this.CustomerId == other.CustomerId; 
        }
        public override int GetHashCode() 
        {
            return CustomerId.GetHashCode(); 
        } 
    }
    
    internal class IEquatableInterface
    {
        static void Main()
        {
            Customer c1 = new Customer { CustomerId = 101, Name = "Arun" }; Customer c2 = new Customer { CustomerId = 101, Name = "Arun Kumar" };
            Console.WriteLine("Are both customers same? " + c1.Equals(c2));
        }
    }
}
