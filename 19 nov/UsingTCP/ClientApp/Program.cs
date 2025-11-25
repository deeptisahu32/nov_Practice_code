using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Remoting.Channels.Tcp;
using RemoteTrn;

namespace ClientApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TcpChannel channel = new TcpChannel();
            ChannelServices.RegisterChannel(channel, false);

            // Connect to remote object
            IMyinter ob = (IMyinter)Activator.GetObject(
                typeof(IMyinter),
                "tcp://localhost:8085/Hi");

            Console.WriteLine("Connected to remote object...");
            Console.Write("Enter your name: ");
            string name = Console.ReadLine();

            string result = ob.Show(name);
            Console.WriteLine(result);


            Console.Read();
        }
    }
}
