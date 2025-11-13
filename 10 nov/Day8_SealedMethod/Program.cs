using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day8_SealedMethod
{
    public class Vehicle
    {
        public virtual void Start()
        {
            Console.WriteLine("Vehicle : run for pre run checks");
        }
    }
    public class Car : Vehicle
    {
        public override void Start()
        {
            base.Start();
            Console.WriteLine("Car : Start with key");
        }
    }
    public class ElectricCar : Vehicle
    {
        public sealed override void Start()
        {
            base.Start();
            Console.WriteLine("ElectricCar : Start with button.");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            ElectricCar car = new ElectricCar();
            car.Start();
            Console.ReadLine();
        }
    }

}
