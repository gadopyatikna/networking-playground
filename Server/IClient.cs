using System.Net.Sockets;

namespace Server;

public interface IClient
{
    Task HandleClientAsync(TcpClient client);
}