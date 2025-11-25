using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Remoting.Channels.Http;
using remotlib1;




namespace ServerApp

{
    public class ServerClass

    {
        public static void Main()

        {
            HttpChannel channel = new HttpChannel(8085);

            ChannelServices.RegisterChannel(channel, false);

            RemotingConfiguration.RegisterWellKnownServiceType(

                typeof(ServiceClass),

                "Hi",

                WellKnownObjectMode.Singleton);

            Console.WriteLine("Server started... Listening on port 8085");

            Console.WriteLine("Press ENTER to stop the server.");

            Console.Read();

        }

    }

}

