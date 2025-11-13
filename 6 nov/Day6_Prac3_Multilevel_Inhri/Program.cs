using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day6_Prac3_Multilevel_Inhri
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Professor professor=new Professor();
            Professor professor1 = new Professor()
            {
                Name = "Deepti",
                Course = "Math"
            };
            professor.Name = "Test";
            professor.Course = "AWS";
            professor.showName();
            professor.showCourse();
            professor.conductResearch();
            Console.ReadLine();
        }
    }
}
