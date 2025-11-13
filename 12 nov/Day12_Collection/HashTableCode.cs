using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day10_Collection
{
    internal class HashTableCode
    {
        static void Main(string[] args)
        {
            Hashtable ht = new Hashtable();

            // adding items using keys and values

            ht.Add(1, "Deepti");
            ht.Add(2, "Rishi");
            ht.Add(3, "Rajat");
            ht.Add(4, "Prashanti");
            ht.Add("eid", 100);
            ht["email"] = "deepti456@gmail.com";
            ht["location"] = "Kanpur";

            Console.WriteLine("Hash Value Table are one by one:");
            Console.WriteLine("First Value : " + ht[1]);
            Console.WriteLine("second value : " + ht[2]);
            Console.WriteLine("Count of value in has table :" + ht.Count);
            Console.WriteLine("The key available or not :" + ht.ContainsKey(3));
            Console.WriteLine("Value is available or not : " + ht.ContainsValue("Rishi"));

            Console.WriteLine("\n table after removed one item throgh key 2:");
            ht.Remove(2);
            foreach (DictionaryEntry item in ht)
            {
                Console.WriteLine(item.Key + " => " + item.Value);
            }
            

            Console.WriteLine("\nHas table keys are :");
            foreach(var item in ht.Keys)
            {
                Console.WriteLine("Key => " + item);
            }

            Console.WriteLine("\nHas table values are :");
            foreach(var item in ht.Values)
            {
                Console.WriteLine("values => " + item);
            }

            Console.WriteLine("\nPrint Whole table with keys and values :");
            foreach(DictionaryEntry item in ht)
            {
                Console.WriteLine(item.Key +" => "+ item.Value);
            }

            //creating array throgh that keys from hashtable

            object[] keyArrays = new object[ht.Keys.Count];
            ht.Keys.CopyTo(keyArrays, 0);
            Console.WriteLine("\n after copying all keys in keyArray :");
            foreach(var item in keyArrays)
            {
                Console.WriteLine(item);
            }

            //creating array throgh values from hashtable

            object[] ValuesArray=new object [ht.Values.Count];
            ht.Values.CopyTo(ValuesArray, 0);
            Console.WriteLine("\nafter copying all values in ValuesArray :");
            foreach(var item in ValuesArray)
            {
                Console.WriteLine(item);
            }

            // creating new hastable copying the data from Hashtable ht

            Hashtable ht2 = new Hashtable();
            foreach(DictionaryEntry item in ht)
            {
                ht2[item.Key] = item.Value;
            }
            Console.WriteLine("\nAfter copying all data in ht2 from ht :");
            foreach (DictionaryEntry item in ht2)
            {
                Console.WriteLine(item.Key + " => " + item.Value);
            }

            // for removing the hashtbalt ht
            Console.WriteLine("\nAfter cleared the ht hastable :");
            ht.Clear();
            Console.WriteLine("After clearning the hastable :" + ht.Count);


            Console.ReadLine();
        }
    }
}
