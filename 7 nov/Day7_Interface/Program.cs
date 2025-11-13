using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Day6_Interface
{

    interface IPaymentProcessor
    {
        void MakePayment(decimal amount);// absrtact method
    }
    class RefundabelPaymentProcessor
    {
        public void RefundPayment(decimal amount)
        {
            Console.WriteLine($"Refunding payment of {amount:c}");
        }
    }
    class PayPalProcessor : RefundabelPaymentProcessor, IPaymentProcessor, ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine($"[Log] {DateTime.Now}:{message}");
        }
        public void MakePayment(decimal amount)
        {
            Console.WriteLine($"Processing Payment of {amount:C} through PayPal");
        }
        
    }
    class PayPal : IPaymentProcessor
    {
        public void MakePayment(decimal amount)
        {
            Console.WriteLine($"Processing Payment of {amount:C} through PayPal");
        }
        public void RefundPayment(decimal amount)
        {
            Console.WriteLine($"Refunding Paymnet of {amount:C} through PayPal");
        }
    }

    class UPIPayment : IPaymentProcessor
    {
        public void MakePayment(decimal amount)
        {
            Console.WriteLine($"Processing Payment of {amount:C} through UPI");
        }
        public void RefundPayment(decimal amount)
        {
            Console.WriteLine($"Refunding Paymnet of {amount:C} through UPI");
        }
    }

    class NetBanking : IPaymentProcessor
    {
        public void MakePayment(decimal amount)
        {
            Console.WriteLine($"Processing Payment of {amount:C} through NetBanking");
        }
        public void RefundPayment(decimal amount)
        {
            Console.WriteLine($"Refunding Paymnet of {amount:C} through NetBanking");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the PAyment Option :");
            int choice = Convert.ToInt32(Console.ReadLine());
            switch (choice)
            {
                case 1:
                    PayPalProcessor payPalProcessor = new PayPalProcessor();
                    payPalProcessor.MakePayment(1000);
                    payPalProcessor.RefundPayment(500.3m);
                    payPalProcessor.Log("Payment of 1000 made through PayPal.");
                    break;
                case 2:
                    IPaymentProcessor upi=new UPIPayment();
                    upi.MakePayment(1000);
                    break;
                case 3:
                    IPaymentProcessor netbanking = new NetBanking();
                    netbanking.MakePayment(1000);
                    break;
                default:
                    Console.WriteLine("Invalid Choice");
                    break;


            }
        }
    }
}

