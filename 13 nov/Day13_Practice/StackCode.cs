using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day13_Practice
{
    internal class StackCode
    {
        static void Main(string[] args)
        {
            Stack stack = new Stack();
            stack.Push(120);
            stack.Push("Deepti");
            stack.Push('A');
            stack.Push(123.90);
            Console.WriteLine("Items in Stack");
            foreach(var item in stack)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("\ntop of the item in stack : " + stack.Peek());

            stack.Pop();
            Console.WriteLine("\nItems in stack after pop :");
            foreach( var item in stack)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("\nTest is there in stack or not " + stack.Contains("test"));
            Console.WriteLine("\nTotal item in stack :" + stack.Count);
            stack.Clear();
            Console.WriteLine("\nTotal item in stack after clear : " + stack.Count);
        }
    }
}
