using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Features_Practice
{
    internal class Parallelization
    {
        public void Nonparellel()
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            //run slower
            for(int i = 0; i < 16; i++)
            {
                Console.WriteLine("non parellel method running" + Thread.CurrentThread.ManagedThreadId);
                Thread.Sleep(1000);
            }
            stopwatch.Stop();
            Console.WriteLine("Total time in second "+stopwatch.ElapsedMilliseconds);
                
        }
        public void Parellel()
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            //runfaster
            Parallel.For(0, 16,i =>{
                Console.WriteLine("parellel method running " +Thread.CurrentThread.ManagedThreadId);
                Thread.Sleep(1000);
            });
            stopwatch.Stop();
            Console.WriteLine("Total time in second " + stopwatch.ElapsedMilliseconds);

        }
        static void Main(string[] args)
        {
            Parallelization parallelization = new Parallelization();
            parallelization.Nonparellel();
            parallelization.Parellel();
        }
    }
}
