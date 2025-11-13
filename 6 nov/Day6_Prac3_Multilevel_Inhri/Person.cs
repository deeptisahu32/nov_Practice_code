using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day6_Prac3_Multilevel_Inhri
{
    public class Person
    {
        public Person()
        {
            Console.WriteLine("Person Constructer called :");
        }
        public string Name;
        public void showName() => Console.WriteLine($"Name : {Name}");
    }
    class Teacher : Person
    {
        public Teacher()
        {
            Console.WriteLine("Teacher Constructer ");
        }
        public string Course;
        public void showCourse() => Console.WriteLine($"Course : {Course}");
    }

    class Professor : Teacher
    {
        public Professor()
        {
            Console.WriteLine("Professor Constructer ");
        }
        public void conductResearch() => Console.WriteLine($"{Name} is Conducting R&D {Course}");
    }
}
