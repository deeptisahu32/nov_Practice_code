using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day8_FuncOverriding
{
    public class ClashOnDelivery:Payment_Method
    {
        public override string Provider => "cash on delivery";

        public override bool ProcessPayment(decimal amount)
        {
            if (amount > 0 && amount <= 1000)
            {
                Console.WriteLine($"Processing Cash on delivery of {amount:C} through {Provider}");
                return true;
            }
            else
            {
                Console.WriteLine("Cash on delivery payment failed : amount exceed limit or is invalid");
                return false;
            }
        }
    }
}
