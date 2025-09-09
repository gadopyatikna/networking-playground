// See https://aka.ms/new-console-template for more information

var client = new TcpSocket.TcpSocket();
client.OnMessageReceived += msg => Console.WriteLine("Received: " + msg);
client.OnDisconnected += () => Console.WriteLine("Disconnected from server");

await client.ConnectAsync("localhost", 8080);

Console.WriteLine("Type messages (or 'exit' to quit):");
while (true)
{
    string? input = Console.ReadLine();
    if (input == null || input.ToLower() == "exit") break;

    await client.SendAsync(input);
}

client.Dispose();