using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Day9_Indexer_overloading
{
    internal class Operator_Overloading
    {
       public static void Main(string[] args)
        {
            Complex C1 = new Complex(23, 12);
            Complex C2 = new Complex(3, 2);
            Complex Sum = C1 + C2;
            Complex Sub = C1 - C2;
            Complex mul = C1 * C2;
            Console.WriteLine(Sum);
            Console.WriteLine(Sub);
            Console.WriteLine(mul);

            Console.WriteLine($"C1==C2 :{C1==C2}");
            Console.WriteLine($"C1!=C2 : {C1 != C2}");
            Console.WriteLine($"Equal method {C1.Equals(C2)}");
            Console.ReadLine();
        }

    }
    public class Complex
    {
     public int Real { get; set; }
     public int Imaginary {  get; set; }

     public string lastOprator = "";
        public Complex(int real, int imaginary)
        {
            Real =real;
            Imaginary =imaginary;
        } 
        public static Complex operator +(Complex C1, Complex C2)
        {
            Complex Result = new Complex(C1.Real + C2.Real, C1.Imaginary + C2.Imaginary);
            Result.lastOprator = "+ (Addition)";
            return Result;
        }
        public static Complex operator -(Complex C1, Complex C2)
        {
            Complex Result=new Complex(C1.Real-C2.Real,C1.Imaginary-C2.Imaginary);
            Result.lastOprator="- (Subtraction)";
            return Result;
        }
        public static Complex operator *(Complex C1, Complex C2)
        {
            Complex Result = new Complex(C1.Real * C2.Real, C1.Imaginary * C2.Imaginary);
            Result.lastOprator = "* (Multiplication)";
            return Result;
        }
        public static bool operator ==(Complex C1, Complex C2)
        {
            return (C1.Real == C2.Real && C1.Imaginary == C2.Imaginary);
        }
        public static bool operator!=(Complex C1,Complex C2)
         {
              return !(C1==C2);

         }
        public override bool Equals(object obj)
        {
            if (obj is Complex other)
            {
                return this.Real == other.Real && this.Imaginary == other.Imaginary;
            }
            return false;
        }


        public override string ToString()
        {
            return $"Operation : {lastOprator} -> Result = {Real}+{Imaginary}i";
        }
    }
}
