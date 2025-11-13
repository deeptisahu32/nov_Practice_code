using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day8_FuncOverriding
{
    public class Payment_Method
    {
        public virtual string Provider => "Genric PAyment Provider";
        public virtual bool ProcessPayment(decimal amount)
        {
            if (amount > 0)
            {
                Console.WriteLine($"Processing Payment of {amount:C} through {Provider}");
                return true;
            }
            else
                return false;
        }
        public void SamplePayment()
        {
            Console.WriteLine("This is sample payment method");
        }
    }
}
