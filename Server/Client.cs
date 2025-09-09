using System.Net.Sockets;
using System.Text;

namespace Server;

public class Client : IClient
{
    public async Task HandleClientAsync(TcpClient client)
    {
        using var stream = client.GetStream();
        var buffer = new byte[1024];

        while (true)
        {
            int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
            if (bytesRead == 0) break; // client closed connection

            string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            Console.WriteLine("Received: " + message);

            string response = "Echo: " + message;
            byte[] respBytes = Encoding.UTF8.GetBytes(response);
            await stream.WriteAsync(respBytes, 0, respBytes.Length);
        }

        Console.WriteLine("Client disconnected.");
    }
}