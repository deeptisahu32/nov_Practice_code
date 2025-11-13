using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Multiple_Inheritence_Day6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Customer customer = new Customer();
            customer.GetProductInfo();
            customer.GetReviews();

            Console.WriteLine("Displaying Customers Details and Product Reviews : ");
            customer.DisplayProductInfo();
            customer.DisplayReviews();
            Console.ReadLine();
        }
    }
}
