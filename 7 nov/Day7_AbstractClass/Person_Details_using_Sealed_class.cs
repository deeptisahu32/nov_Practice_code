using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day6_AbstractClass
{
    public sealed class Person_Details_using_Sealed_class
    {
     public string Email { get; set; }
     public string LockNumber {  get; set; }
     public string GenricCode {  get; set; }
        public void GetPersonDetails()
        {
            Console.WriteLine("Enter the Email,LockNumber,GenricCode");
            Email= Console.ReadLine();
            LockNumber= Console.ReadLine();
            GenricCode= Console.ReadLine();
            Console.WriteLine("Email :" + Email);
            Console.WriteLine("LockNumber :" + LockNumber);
            Console.WriteLine("GenricCode :" + GenricCode);
        }

    }
    //public class EmployeeDetails : Person_Details_using_Sealed_class
    //{
    //    //This will give complile time error beacuse Person_Details is sealed

    //}
}
