using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day8_FuncOverriding
{
    public class CreditCardPayment:Payment_Method
    {
        public override string Provider => "Credit card Provider";

        public override bool ProcessPayment(decimal amount)
        {
            base.ProcessPayment(3000);
            if (amount>0 && amount <= 5000)
            {
                Console.WriteLine($"Processing Card Payment of {amount:C} through {Provider}");
                return true;
            }
            else
            {
                Console.WriteLine("Credit card payment failed : amount exceed limit or is invalid");
                return false;
            }
        }
    }
}
