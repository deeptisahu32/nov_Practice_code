using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day5_Properties_Prac
{
    class Student
    {
        private int age;
        private string name;
        private double salary=40000;
        private string password = "Ds2003";
        public int Age
        {
            get { return age; } //read only property

            set {
                if (value < 0 && value > 120)
                    Console.WriteLine("that is not valid age");
                age = value; 
            } //write only property
            
        }
        public string Name
        {
            get{ return name; }//read only property
            set { name = value; } //write only property
        }
        public double Salary
        {
            set { salary = value; } //write only property
        }
        public string Password
        {
            get { return password; }
        }
       
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student();
            student.Age = 30;
            student.Name = "Deepti";
            student.Salary = 23000;
            //student.Password = "234";

            Console.WriteLine("Name " + student.Name);
            Console.WriteLine("Age " + student.Age);
            //Console.WriteLine("Salary " + student.Salary);
            Console.WriteLine("Password " + student.Password);
        }
    }
}
