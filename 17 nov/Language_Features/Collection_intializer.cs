using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Language_Features
{
    internal class Collection_intializer
    {        
        static void Main(string[] args)
        {
            students students = new students();
            students.CollectionDemo();
        }
    }
    class students
    {
        int studentid;
        string studentname;
        public void CollectionDemo()
        {
            // feature : easy and  best way to initialize list

            List<students> s1 = new List<students>();

            //first way
            
            students ob1 = new students();
            ob1.studentid = 100;
            ob1.studentname = "Deepti";

            students ob2 = new students();
            ob2.studentid = 100;
            ob2.studentname = "Deepti";

            s1.Add(ob1);
            s1.Add(ob2);
            foreach (students s in s1)
            {
                Console.WriteLine($"{s.studentid} , {s.studentname}");
            }

            //second way
            List<students> s2 = new List<students>();
            {
                new students() { studentid = 100, studentname = "Deepti" };
                new students() { studentid = 101, studentname = "rishi" };
            };
            foreach (students item in s2)
            {
                Console.WriteLine($"{item.studentid} , {item.studentname}");
            }

        }
    }
}
