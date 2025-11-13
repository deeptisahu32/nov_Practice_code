using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day5_Properties_Prac
{
    class Customer
    {
        // Auto impliment properties
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string Email { get; set; }
        public string Phonenumber { get; set; }

        public void DisplayCustomerInfo()
        {
            Console.WriteLine("Customer Id :" + CustomerId);
            Console.WriteLine("CustomerName :" + CustomerName);
            Console.WriteLine("Email :" + Email);
            Console.WriteLine("Phonenumber :" + Phonenumber);
        }
    }
    internal class AutoProperties
    {
        static void Main(string[] args)
        {
            Customer customer = new Customer();
            Console.WriteLine("Enter the customer details :");
            Console.WriteLine(" ");
            Console.WriteLine("Enter Customer ID :");
            customer.CustomerId = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Customer name :");
            customer.CustomerName=Console.ReadLine();
            Console.WriteLine("Enter Customer Email :");
            customer.Email = Console.ReadLine();
            Console.WriteLine("Enter customer number :");
            customer.Phonenumber = Console.ReadLine();  

            customer.DisplayCustomerInfo();
            Console.ReadKey();
        }
    }
}
