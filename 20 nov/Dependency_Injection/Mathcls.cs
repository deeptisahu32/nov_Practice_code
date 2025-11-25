using System;
using Unity;

namespace Dependency_Injection
{
    // Service interface
    interface Iservice
    {
        void Add(int x, int y);
    }

    // Service implementation
    class service : Iservice
    {
        public void Add(int x, int y)
        {
            Console.WriteLine($"The sum is {x + y}");
        }
    }

    internal class Mathcls
    {
        private readonly Iservice _service;

        // Constructor Injection
        public Mathcls(Iservice service)
        {
            _service = service;
        }

        public void show()
        {
            _service.Add(10, 20);
        }

        static void Main(string[] args)
        {
            // Create Unity container
            IUnityContainer u = new UnityContainer();

            // Register types
            u.RegisterType<Iservice, service>();
            u.RegisterType<Mathcls>();

            // Resolve Mathcls (Unity injects Iservice automatically)
            var res = u.Resolve<Mathcls>();
            res.show();

            Console.ReadLine();
        }
    }
}