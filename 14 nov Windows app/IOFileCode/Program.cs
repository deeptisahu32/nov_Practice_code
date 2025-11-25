using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace IOFileCode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string FilePath = "C:\\Users\\deeptisa\\OneDrive - Infinite Computer Solutions (India) Limited\\Desktop\\training_session_2\\nov\\Practice\\14 nov Windows app\\IOFileCode\\test.txt";

            // writing to file

            using(StreamWriter writer = new StreamWriter(FilePath))
            {
                writer.WriteLine("This is the first Line:");
                writer.WriteLine("Hi, My name is deepti");
            }

            // Reading the file 

            using(StreamReader reader = new StreamReader(FilePath))
            {
                string Content=reader.ReadToEnd();
                Console.WriteLine("File Content :");
                Console.WriteLine(Content);

            }

            // Appending in file

            using (StreamWriter writer = new StreamWriter(FilePath, true))
            {
                writer.WriteLine("Appending a new line in text file");
            }

            //reading the update file

            using(StreamReader reader = new StreamReader(FilePath))
            {
                string Content=reader.ReadToEnd();
                Console.WriteLine("Updated File Content :");
                Console.WriteLine(Content);

            }
            Console.ReadLine();
        }
    }
}
