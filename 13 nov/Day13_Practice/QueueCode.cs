using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day13_Practice
{
    internal class QueueCode
    {
        static void Main(string[] args)
        {
            Queue queue = new Queue();
            queue.Enqueue(100);
            queue.Enqueue("Deepti");
            queue.Enqueue('D');
            queue.Enqueue(140.56);
            queue.Enqueue(true);
            foreach(Object item in queue)
            {
                Console.WriteLine(item);
            }

            queue.Dequeue();
            Console.WriteLine("\nAfter Dequeue :" + queue.Count);

            Console.WriteLine("\ntop item in queue :" + queue.Peek());
            Console.ReadLine();
        }
    }
}
