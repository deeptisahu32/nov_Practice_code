using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day10_Collection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayList arrayList=new ArrayList();
            Console.WriteLine("Initial Capacity => " + arrayList.Capacity);

            arrayList.Add(12);
            Console.WriteLine("Capacity after adding one item => " +arrayList.Capacity);

           
            Console.WriteLine("\nAdding fruits name");

            arrayList.Add("Mango");
            arrayList.Add("Apple");
            arrayList.Add("Grapes");
            Console.WriteLine("Capacity after adding  3 fruits items => " + arrayList.Capacity);

            
            Console.WriteLine("\nitems in arraylist is => ");
            foreach(var items in arrayList)
            {
                Console.WriteLine(items);
            }

            //Removing the items through there name

            
            Console.WriteLine("\nRemoved item through their name using remove");
            arrayList.Remove("Mango");
            Console.WriteLine("after removed mango item\n");
            
            foreach(var items in arrayList)
            {
                Console.WriteLine(items);
            }

            Console.WriteLine("after removed Mango item their capacity => " + arrayList.Capacity);

           
            Console.WriteLine("\nAgain adding some Name as items in arraylist");
            arrayList.Add("Deepti");
            arrayList.Add("Ashritha");
            arrayList.Add("Rishi");
            arrayList.Add("Rajat");
          
            Console.WriteLine("\nShowing new name items:");
            foreach(var items in arrayList)
            {
                Console.WriteLine(items);
            }
            Console.WriteLine("After Adding the Names items in Arraylist the new capacity => " + arrayList.Capacity);

            // now using insert we add the items using insert we can insert the items anywhere in list we want

            arrayList.Insert(5, "Prashanti");
            Console.WriteLine("");
            Console.WriteLine("Showing items after using insert");
            foreach(var items in arrayList)
            {
                Console.WriteLine(items);
            }
            Console.WriteLine("after adding one more name using insert capacity => " + arrayList.Capacity);

            // now i am creating new arraylist

            Console.WriteLine("New arraylist");

            ArrayList arrayList1 = new ArrayList();

            //Adding items in new arraylist

            arrayList1.Add("First item");
            arrayList1.Add("Second item");
            Console.WriteLine("Adding arraylist1 item in arraylist\n");
            
            arrayList.AddRange(arrayList1);
            Console.WriteLine("Capacity after adding arraylist1 item into arraylist => " +arrayList.Capacity);

            //creating new arraylist as deplist

            ArrayList deplist= new ArrayList() { "HR","Manager","ITSG","Finance","Admin"};

            // now insterting  department list into arraylist

            arrayList.InsertRange(2,deplist);
            Console.WriteLine("Capacity after inserted deplist range into arraylist => "+arrayList.Capacity);

            //showing the arraylist item after insterting deplist into arraylist

            
            Console.WriteLine("\nArraylist items after inserting the deplist range in second position into arraylist");
            foreach(var items in arrayList)
            {
                Console.WriteLine(items);
            }

            //now checking that items is in the the list or not usning contains

           
            Console.WriteLine("\nChecking HR Items is in that or not :"+ arrayList.Contains("HR"));

            // counting the items in list

            Console.WriteLine("How many itrms in the arraylist => "+arrayList.Count);

            // Accessing the items using index

            Console.WriteLine("in 4 index which items is => " + arrayList[3]);

            // GetRange
          
            Console.WriteLine("\nUsing GetRange we can extract the item values from one array list into nre arraylist\n");
         
            ArrayList arrayList2 = arrayList.GetRange(2,4);
            Console.WriteLine("ArrayList2 Values are :");
            foreach(var items in arrayList2)
            {
                Console.WriteLine(items);
            }

            // reverse
          
            Console.WriteLine("\nAfter reverse the arraylist2 :");
            arrayList2.Reverse();
            foreach(var items in arrayList2)
            {
                Console.WriteLine(items);
            }

            //Removerange
       
            Console.WriteLine("\nAfter removing the items from range 2,2 in arraylist2");
            arrayList2.RemoveRange(2, 2);

            foreach(var items in arrayList2)
            {
                Console.WriteLine(items);
            }

            //RemoveAt
          
            Console.WriteLine("\nafter remove index number 1  item in arraylist2");
            arrayList2.RemoveAt(1);
            foreach(var items in arrayList2)
            {
                Console.WriteLine(items);
            }
            Console.ReadLine();

        }
    }
}
