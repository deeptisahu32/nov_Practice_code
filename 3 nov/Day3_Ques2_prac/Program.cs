using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day3_Ques2_prac
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int student, Marks;
            Console.WriteLine("Enter the number of student");
            student = Convert.ToInt32(Console.ReadLine());
            Marks = 5;
            int[,] Marksheet = new int[student, Marks];
            for(int i = 0; i < student; i++)
            {
                Console.WriteLine($"Enter the marks for student {i + 1}");
                for (int j = 0; j < Marks; j++)
                {
                    Console.WriteLine($"Enter the Marks for subject {j + 1}");
                    Marksheet[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }
            Console.WriteLine("Showing the Marks of Students");
            for (int i = 0; i < student; i++)
            {
                int total = 0;
                Console.WriteLine($"\nStudents {i+1}  Marks are\n");
                for (int j = 0; j < Marks; j++)
                {
                    Console.Write(Marksheet[i, j]+"\t");
                    total += Marksheet[i, j];
                }
                Console.WriteLine($"sum of marks {total}");
            }
            Console.ReadLine();

        }
    }
}
