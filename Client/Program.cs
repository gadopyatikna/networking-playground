using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

class SocketUtility
{
    static async Task Main(string[] args)
    {
        if (args.Length < 2)
        {
            Console.WriteLine("Usage: SocketUtility <host> <port>");
            return;
        }

        string host = args[0];
        if (!int.TryParse(args[1], out int port))
        {
            Console.WriteLine("Invalid port number.");
            return;
        }

        try
        {
            await RunClientAsync(host, port);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static async Task RunClientAsync(string host, int port)
    {
        using var client = new Socket(SocketType.Stream, ProtocolType.Tcp);

        Console.WriteLine($"Connecting to {host}:{port}...");
        await client.ConnectAsync(host, port);
        Console.WriteLine("Connected!");

        while (true)
        {
            Console.Write("Enter message (or 'exit' to quit): ");
            string? message = Console.ReadLine();
            if (string.IsNullOrEmpty(message) || message.ToLower() == "exit")
                break;

            byte[] sendBuffer = Encoding.UTF8.GetBytes(message);
            await client.SendAsync(sendBuffer, SocketFlags.None);

            // Receive response
            var recvBuffer = new byte[1024];
            int bytesReceived = await client.ReceiveAsync(recvBuffer, SocketFlags.None);
            string response = Encoding.UTF8.GetString(recvBuffer, 0, bytesReceived);

            Console.WriteLine($"Received: {response}");
        }

        Console.WriteLine("Closing connection...");
        client.Shutdown(SocketShutdown.Both);
        client.Close();
    }
}