using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Language_Features
{
    internal class Global_Namespace_Qualifier
    {
        public void GlobalNSDemo()
        {
            //working wit namespace
            //how we called Hi method from Myns Namespace
            // normally we can do like this
            /**
            Myns.c1 ob= new Myns.c1();
            ob.Hi();
            **/
            c1 ob= new c1();
            ob.Display();

            // but how we called the class which is ouside the namespace
            //for that we can use global namespace
            global::c1 ob1 = new global::c1();
            ob1.Hi();

            
        }
        static void Main(string[] args)
        {
            //normally we can do like this
            Global_Namespace_Qualifier global_Namespace_Qualifier = new Global_Namespace_Qualifier();
            global_Namespace_Qualifier.GlobalNSDemo();
        }
    }
    public class c1
    {
        public void Display()
        {
            Console.WriteLine("Display called");
        }
    }

}
public class c1
{
    public void Hi()
    {
        Console.WriteLine("Hi called");
    }
}
/**
namespace Myns
{
    public class c1
    {
        public void Hi()
        {
            Console.WriteLine("Hi called");
        }
    }

}
**/
//now if i remove namespace Myns how we called this

