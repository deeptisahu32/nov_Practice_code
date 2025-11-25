using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Console;


namespace Features_Practice
{
    internal class Awaitmethod
    {
        /**
         * var t1 = Task.Run(() =>
            {
                WriteLine("Print numbers 1-5\n");
                for (int i = 1; i <= 5; i++)
                    WriteLine(i);                  
            });
            var t2 = Task.Run(() =>
            {
                WriteLine("\nPrint numbers 1-6\n");
                for (int i = 6; i <= 10; i++)
                    WriteLine(i);
            });
            var t3 = Task.Run(() =>
            {
                WriteLine("All numbers Printed");
            });
            Task.WaitAll(t1,t2,t3);
            WriteLine("Done");
         * **/
        // using await we can more simplyfy the code of task witout using var and wait 
        public async void Awaituse()
        {
            await Task.Run(() =>
            {
                for (int i = 0; i < 10; i++)
                {
                    WriteLine("method 1");
                    Thread.Sleep(1000);
                }

            });
            await Task.Run(() =>
            {
                for (int i = 0; i < 5; i++)
                {
                    WriteLine("method 2");
                    Thread.Sleep(1000);
                }
            });
            WriteLine("Both the task complete successfully");
            
        }
        
       static void Main(string[] args)
        {
            Awaitmethod awaitmethod = new Awaitmethod();
            awaitmethod.Awaituse();
        }

    }
}
