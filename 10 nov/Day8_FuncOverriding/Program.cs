using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day8_FuncOverriding
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CreditCardPayment creditCardPayment = new CreditCardPayment();
            creditCardPayment.ProcessPayment(3000);
            creditCardPayment.SamplePayment();
            Console.WriteLine($"{creditCardPayment.Provider}");
            ClashOnDelivery clashOnDelivery = new ClashOnDelivery();
            clashOnDelivery.ProcessPayment(7000);
            Console.ReadLine();
        }
    }
}
