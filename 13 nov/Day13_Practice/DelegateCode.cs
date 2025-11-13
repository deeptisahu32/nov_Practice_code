using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day13_Practice
{
    public delegate void PrintNumberDelegate(int number);
    public delegate string GreetDelegate(string str);
    internal class DelegateCode
    {
        static void Main(string[] args)
        {
            //PrintNumberDelegate printumberDelegate = new PrintNumberDelegate(PrintNumber);

            // Single cast Delegate

            PrintNumberDelegate printNumberDelegate = PrintNumber;
            GreetDelegate greetDel = GreetMessage;
            printNumberDelegate(12000);
            printNumberDelegate(23000);

            //multicast Delegate

            printNumberDelegate += DisplayMessage;
            printNumberDelegate += ShowDate;

            Console.WriteLine("\n\nMulticast delegate demo");
            printNumberDelegate(30000);

            //remove the method from the invocation list

            printNumberDelegate -= DisplayMessage;
            Console.WriteLine("\nMulticast delegate demo after removing refrence of displaymessage");
            printNumberDelegate(3);
            Console.WriteLine(greetDel("Deepti"));
            Console.ReadLine();

        }
        public static void PrintNumber(int number)
        {
            Console.WriteLine("number {0:C}" , number);
        }
        public static void DisplayMessage(int customerId)
        {
            Console.WriteLine($"Hello from {customerId}");
        }
        public static void ShowDate(int dummy)
        {
            Console.WriteLine(DateTime.Now.ToShortDateString());
        }
        public static string GreetMessage(string str)
        {
            return "Hello "+str;
        }
    }
}
