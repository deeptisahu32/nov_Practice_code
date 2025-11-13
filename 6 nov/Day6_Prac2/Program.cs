using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day6_Prac2
{
    internal class Program
    {
        class StudentMarks
        {
            private int[] marks = new int[5];
            public int this[int index]
            {
                get 
                {
                    if (index<0 || index >= marks.Length)
                    {
                        Console.WriteLine("Invalid Index Returning -1");
                        return 0;

                    }

                    return marks[index]; 
                }
                set
                {
                    if(index<0 || index >= marks.Length)
                    {
                        Console.WriteLine("Invalid Index , can not set value");
                    }
                    else
                    {
                        marks[index] = value;
                    }
                }
            }
            public void DisplayMarks()
            {
                Console.WriteLine("Marks of the student :");
                for(int i = 0; i < marks.Length; i++)
                {
                    Console.WriteLine($"student {i + 1}: {marks[i]}");
                }
            }
        }
        static void Main(string[] args)
        {
            StudentMarks studentMarks = new StudentMarks();

            // setting marks using indexer

            studentMarks[0] = 43;
            studentMarks[1] = 54;
            studentMarks[2] = 32;
            studentMarks[3] = 56;
            studentMarks[4] = 87;

            // Attempting to set an invalid index

            studentMarks[5] = 99; // should display a error message

            // getting marks using indexer

            for(int i = 0; i < 5; i++)
            {
                Console.WriteLine($"marks of the studnet {i + 1} : {studentMarks[i]}");
            }

            //Attempting to getting the invalid index

            Console.WriteLine($"marks of the student 6 : {studentMarks[5]}"); //should display an error msg

            // Display All Marks

            studentMarks.DisplayMarks();

            EmployeeListIndex employee = new EmployeeListIndex();
            Console.WriteLine($"employee[0]:{employee[2]}");

            Console.ReadLine();

        }
    }
}
