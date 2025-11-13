using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day13_Practice
{
    
    internal class ActionDelegateCode
    {

        public delegate void PrintDelegate(int value);

        static void Main(string[] args)
        {
            // Example for Action Deleagte

            // PrintDelegate printDel1 = new PrintDelegate(ConsolePrint);

            // OR

            PrintDelegate printDelegate = ConsolePrint;
            printDelegate(100);

            // Action Deleagte Ex 2

            Action<int> printAction = ConsolePrint;
            printAction(300);

            // Action Deleagte with Anonymos Method

            Action<string> greet = delegate (string name)
            {
                Console.WriteLine("Hello from anonymos method " + name);
            };
            greet("Deepti");

            //Example for lambda Expression with Action deleagte

            //Action<string> greet = name => Console.WriteLine("Hello " + name);
            //greet("Sahu");
            Console.ReadLine();

        }
        public static void ConsolePrint(int i)
        {
            Console.WriteLine("Console Print function " + i);
        }
        public static void greetmessage(string name)
        {
            Console.WriteLine("Hello " + name);
        }
    }


}
