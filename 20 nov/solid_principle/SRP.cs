using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace solid_principle
{
    //user model
    public class Student
    {
        public int Rollnumber { get; set; }
        public string Name { get; set; }
        public int Marks { get; set; }
        public string Email {  get; set; }
    }
    internal class SRP
    {
        //class for save student details
        public class StudentDetails
        {
            public void SaveStudent(Student student)
            {
                Console.WriteLine($"Student ({student.Rollnumber} => {student.Name}) is saved in database");
            }           
        }
        public class sentEmailtoStudent
        {
            public void sentEmail(Student student)
            {
                Console.WriteLine($"hi , sent Email successfully to {student.Email}");
            }
        }
        public class ForResult
        {
            public void gettingResult(Student student)
            {
                if (student.Marks >= 90)
                    return "A";
                else if (student.Marks >= 80)
                    return "B";
                else if (student.Marks >= 60)
                    return "C";
                else
                    return "Fail";
            }
        }
        static void Main(string[] args)
        {
            Student student = new Student
            {
                Rollnumber = 1,
                Name = "Deepti",
                Marks = 90,
                Email = "deepti90@gmail.com"
            };
            StudentDetails ob = new StudentDetails();
            sentEmailtoStudent ob1=new sentEmailtoStudent();
            ForResult ob2=new ForResult();

            //perform action
            ob.SaveStudent(student);
            ob1.sentEmail(student);
            ob2.
        }
    }
}
