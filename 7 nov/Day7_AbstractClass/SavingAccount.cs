using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day6_AbstractClass
{
    public class SavingAccount:BankAccount
    {
        public SavingAccount(string accountNumber, double intialBalance) : base(accountNumber, intialBalance)
        {
        }
        public override void CalculateInterest()
        {
            double interest = Balance * 0.04; // 4% interest
            Balance += interest;
            Console.WriteLine($"interrest of {interest} added. new balance is {Balance}");
        }

    }
}
