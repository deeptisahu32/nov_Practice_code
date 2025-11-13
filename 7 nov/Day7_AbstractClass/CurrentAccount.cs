using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day6_AbstractClass
{
    public class CurrentAccount:BankAccount
    {
        public CurrentAccount(string accountNumber, double intialBalance) : base(accountNumber, intialBalance)
        {

        }
        public override void CalculateInterest()
        {
            Console.WriteLine("Current Accoutn do not earn any interest");
        }
    }
}
