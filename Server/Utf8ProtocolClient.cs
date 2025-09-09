using System.Net.Sockets;
using System.Text;

namespace Server;

public class Utf8ProtocolClient : IClient
{
    public async Task HandleClientAsync(TcpClient client)
    {
        using var stream = client.GetStream();
        using var reader = new StreamReader(stream, Encoding.UTF8);
        using var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

        try
        {
            while (true)
            {
                // Read request line
                string requestLine = await reader.ReadLineAsync();
                if (string.IsNullOrEmpty(requestLine)) break;

                string[] parts = requestLine.Split(' ', 2);
                if (parts.Length != 2)
                {
                    await writer.WriteLineAsync("400 Bad Request");
                    continue;
                }

                string command = parts[0].ToUpperInvariant();
                string path = parts[1];

                // Read headers (until empty line)
                string line;
                while (!string.IsNullOrEmpty(line = await reader.ReadLineAsync()))
                {
                    Console.WriteLine("Header: " + line);
                }

                // Read payload if command is POST or ECHO
                string payload = "";
                if (command == "POST" || command == "ECHO")
                {
                    // Simple approach: read until empty line or end of stream
                    payload = await reader.ReadLineAsync() ?? "";
                }

                Console.WriteLine($"Command: {command}, Path: {path}, Payload: {payload}");

                // Generate response
                string response = route(path, payload, command);
                
                await writer.WriteLineAsync("200 OK");
                await writer.WriteLineAsync(response);
                await writer.WriteLineAsync(); // end of response
            }
        }
        catch (IOException)
        {
            // client disconnected
        }

        Console.WriteLine("Client disconnected.");
    }
    
    static string route(string path, string payload, string command)
    {
        if (command == "GET")
        {
            return path switch
            {
                "/hello" => "Hello! This is a GET response.",
                "/time" => $"Server time: {DateTime.Now}",
                _ => $"Unknown GET path: {path}"
            };
        }

        if (command == "POST" || command == "ECHO")
        {
            return path switch
            {
                "/reverse" => Reverse(payload),
                "/upper" => payload.ToUpperInvariant(),
                "/lower" => payload.ToLowerInvariant(),
                "/echo" => payload,
                _ => $"Unknown path for {command}: {path}"
            };
        }

        return $"Unknown command: {command}";
    }

    static string Reverse(string s)
    {
        char[] arr = s.ToCharArray();
        Array.Reverse(arr);
        return new string(arr);
    }
}