using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day3_ques3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // This Reversed array code

            //int[] newarray = new int[5] { 2, 4, 1, 2, 3 };
            //foreach (var item in newarray)
            //{
            //    Console.Write(item + "\t");
            //}
            //Console.WriteLine("\narray after reversed");
            //Array.Reverse(newarray);
            //foreach (var item in newarray)
            //{
            //    Console.Write(item + "\t");
            //}
            //Console.ReadLine();


            // reverse in 2D Array

            int[,] arr2D = { { 2, 3, 4, 5 }, { 2, 5,6, 7 } };
            int rows = arr2D.GetLength(0);
            int cols = arr2D.GetLength(1);

            Console.WriteLine("Original Array :");
            for(int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write(arr2D[i, j] + " ");
                }
                Console.WriteLine();
            }

            // Reverse method

            Console.WriteLine("\n Reversed Array :");
            for(int i = rows - 1; i >= 0; i--)
            {
                for(int j=cols-1;j>=0;j--)
                {
                    Console.Write(arr2D[i, j] + " ");
                }
                Console.WriteLine();
            }

            // This is jagged aray code

            //int[][] jagarr = new int[4][];

            //jagarr[0] = new int[2] { 3, 5 };
            //jagarr[1] = new int[4] { 2, 4, 1, 2 };
            //jagarr[2] = new int[3] { 2, 4, 1 };
            //jagarr[3] = new int[6] { 2, 1, 3, 1, 2, 4 };

            //for (int i=0; i < jagarr.Length; i++)
            //{
            //    Console.Write($"Row {i + 1}: \t");
            //    for (int j = 0; j < jagarr[i].Length; j++)
            //    {
            //        Console.Write(jagarr[i][j] + "\t");
            //    }
            //    Console.WriteLine();
            //}
            //Console.ReadLine();
        }
    }
}
