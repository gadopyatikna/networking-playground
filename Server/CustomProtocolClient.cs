using System.Net.Sockets;
using System.Text;

namespace Server;

public class CustomProtocolClient : IClient
{
    //[4 bytes length prefix][1 byte command][payload...]
    public async Task HandleClientAsync(TcpClient client)
    {
        using var stream = client.GetStream();

        try
        {
            while (true)
            {
                // Read length prefix (4 bytes)
                byte[] lengthBuf = new byte[4];
                if (!await ReadExactAsync(stream, lengthBuf, 4)) break;

                int length = BitConverter.ToInt32(lengthBuf, 0); // lil-endian by default
                if (length <= 0) break;

                // Read command byte
                byte[] cmdBuf = new byte[1];
                if (!await ReadExactAsync(stream, cmdBuf, 1)) break;
                byte command = cmdBuf[0];

                // Read payload
                byte[] payloadBuf = new byte[length];
                if (!await ReadExactAsync(stream, payloadBuf, length)) break;
                string payload = Encoding.UTF8.GetString(payloadBuf);

                Console.WriteLine($"Command {command}, Payload: {payload}");

                string response = HandleCommand(command, payload);
                byte[] respBytes = Encoding.UTF8.GetBytes(response);

                // Write response length + payload
                byte[] respLength = BitConverter.GetBytes(respBytes.Length);
                await stream.WriteAsync(respLength, 0, respLength.Length);
                await stream.WriteAsync(respBytes, 0, respBytes.Length);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        Console.WriteLine("Client disconnected.");
    }

    static string HandleCommand(byte command, string payload)
    {
        return command switch
        {
            0x01 => payload.ToUpperInvariant(),
            0x02 => Reverse(payload),
            _    => $"Unknown command {command}: {payload}"
        };
    }

    static string Reverse(string s)
    {
        char[] arr = s.ToCharArray();
        Array.Reverse(arr);
        return new string(arr);
    }

    static async Task<bool> ReadExactAsync(NetworkStream stream, byte[] buffer, int size)
    {
        int read = 0;
        while (read < size)
        {
            int bytesRead = await stream.ReadAsync(buffer, read, size - read);
            if (bytesRead == 0) return false; // connection closed
            read += bytesRead;
        }

        return true;
    }
}