using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Features_Practice
{
    internal class TupleClass
    {
        public (int, string) TupleMethod()
        {
            int id = 10;
            string name = "Deepti";
            return (id, name);
        }
        static void Main(string[] args)
        {
            TupleClass obj = new TupleClass();
            // first way
            var result = obj.TupleMethod();

            // Print the tuple values
            Console.WriteLine($"ID: {result.Item1}, Name: {result.Item2}");

            //second way using Decontruction

            (var id,var name)=obj.TupleMethod();
            Console.WriteLine($"ID: {id}, Name: {name}");



        }
    }
}
