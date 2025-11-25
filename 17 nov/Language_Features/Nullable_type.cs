using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Language_Features
{
    internal class Nullable_type
    {
        public void NullableDemo()
        {
            //string Name = "Deepti";
            //int age = 23;

            //now i am assigning value as null
            string Name1 = null;
            //int age1 = null; //=> no in integer type null value we can not assign

            // so now for this solution we can use nullabel type for that we can use ? mark symbol between type and variable
            int ?age2 = null;

            if (age2.HasValue)
            {
                Console.WriteLine("Age : " + age2);
            }
            else
            {
                Console.WriteLine("age is null");
            }

        }
        static void Main(string[] args)
        {
            Nullable_type nullable_Type = new Nullable_type();
            nullable_Type.NullableDemo();
        }
    }
}
