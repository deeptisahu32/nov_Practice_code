using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day13_Practice
{
    internal class SortedListCode
    {
        static void Main(string[] args)
        {
            //SortedList<int,string> products=new SortedList<int,string>();
            //products.Add(1, "Mobile");
            //products.Add(2, "Laptop");
            //products.Add(3, "Charger");
            //products.Add(4, "Camera");

            //foreach(var item in products)
            //{
            //    Console.WriteLine($"Keys : {item.Key} , Values : {item.Value}");
            //}

            SortedList<int, string> inventory = new SortedList<int, string>();
            inventory.Add(1,"Sugar-20kg");
            inventory.Add(2,"Wheet-12kg");
            inventory.Add(3,"Dal-23kg");
            inventory.Add(4,"oil-2Ltr");
            inventory.Add(5,"salt-1kg");

            Console.WriteLine("\nFirst item code :" + inventory.Keys[0]);
            Console.WriteLine("\nLast item Name : " + inventory.Values[inventory.Count - 1]);
            Console.WriteLine("\nInventory Details");

            foreach (var item in inventory)
            {
                Console.WriteLine($"Keys : {item.Key} , Values : {item.Value}");
            }

            // Search by key Concept

            Console.WriteLine("\nEnter the key to search inventory");
            int KeyToSearch = Convert.ToInt32(Console.ReadLine());
            if (inventory.ContainsKey(KeyToSearch))
            {
                Console.WriteLine("Item Found :" + inventory[KeyToSearch]);
            }
            else
            {
                Console.WriteLine("item not found");
            }

            //search by value concept

            Console.WriteLine("\nEnter the value to search inventory");
            string ValueToSearch=Console.ReadLine();
            if (inventory.ContainsValue(ValueToSearch))
            {
                Console.WriteLine("Item Found with key :" +inventory.IndexOfValue(ValueToSearch));
            }
            else
            {
                Console.WriteLine("Item not found");
            }

            //Update value Concept

            Console.WriteLine("\nEnter the key for update the inventory details");
            int KeyToUpdate=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("\nEnter new inventory Name");

            string newInventoryValue =Console.ReadLine();
            inventory[KeyToUpdate] = newInventoryValue;
            Console.WriteLine("update value :" + inventory[KeyToUpdate]);

            // Remove the key

            Console.WriteLine("\nRemoving item through key");
            inventory.Remove(3);
            Console.WriteLine("\nAfter Removed the key 3");
            foreach(var item in inventory)
            {
                Console.WriteLine($"Keys : {item.Key} , Values : {item.Value}");

            }

            // Remove by index

            Console.WriteLine("\nRemoving inventory through index");
            inventory.RemoveAt(0);
            Console.WriteLine("\nAfter removed by index");
            foreach (var item in inventory)
            {
                Console.WriteLine($"Keys : {item.Key} , Values : {item.Value}");

            }

            //Get index of key
            Console.WriteLine("\n getting index of key");
            Console.WriteLine($"Index of key 4 : " + inventory.IndexOfKey(4));

            inventory.Clear();
            Console.ReadLine();
        }
    }
}
