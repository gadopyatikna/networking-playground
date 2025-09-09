using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using Server;

class TcpServer
{
    static async Task Main()
    {
        var listener = new TcpListener(IPAddress.Loopback, 8080);
        listener.Start();
        Console.WriteLine("Server listening on 127.0.0.1:8080 ...");

        while (true)
        {
            var client = await listener.AcceptTcpClientAsync();
            Console.WriteLine("Client connected.");

            var protocolClient = new CustomProtocolClient();
            _ = protocolClient.HandleClientAsync(client);
        }
    }
}