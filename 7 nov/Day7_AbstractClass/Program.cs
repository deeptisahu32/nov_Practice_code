using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day6_AbstractClass
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SavingAccount mysaving= new SavingAccount("SA102",1000);
            mysaving.Deposit(500);
            mysaving.CalculateInterest();

            CurrentAccount currentAccount = new CurrentAccount("CA01", 2000);
            currentAccount.Deposit(500);
            currentAccount.CalculateInterest();
            Console.ReadLine();

        }
    }
}
