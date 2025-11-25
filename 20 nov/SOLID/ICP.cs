using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UsingSrp
{
    public interface IWorkable
    {
        void Work();
    }
    public interface IEatable
    {
        void Eat();
    }
    public interface IManageable
    {
        void ManagesTeam();
    }


    internal class ICP
    {

        public class Worker : IWorkable, IEatable
        {
            public void Work()
            {
                Console.WriteLine("Worker is working.");
            }

            public void Eat()
            {
                Console.WriteLine("Worker is eating.");
            }
        }

        public class Manager : IWorkable, IEatable, IManageable
        {
            public void Work()
            {
                Console.WriteLine("Manger is Working");
            }
            public void Eat()
            {
                Console.WriteLine("Manager is Eating");
            }
            public void ManagesTeam()
            {
                Console.WriteLine("Manger is managing Team");
            }
        }
        public static void Main(string[] args)
        {

            Worker worker = new Worker();
            worker.Work();
            worker.Eat();

            Manager manager = new Manager();
            manager.Work();
            manager.Eat();
            manager.ManagesTeam();

            Console.ReadLine();

        }
    }
}
