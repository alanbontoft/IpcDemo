using System;
using System.Threading.Tasks;
using Grpc.Core;
using IpcDemo;

class Program
{
    static async Task Main(string[] args)
    {
        const string Target = "localhost:50051";

        var channel = new Channel(Target, ChannelCredentials.Insecure);
        var client = new IpcService.IpcServiceClient(channel);

        var reply = await client.MsgExchangeAsync(new MsgRequest
        {
            Name = "Hello from the client",
            Temperature = 25.0,
            Location = "Plant Room"
        });

        Console.WriteLine($"Reply from server: {reply.Message}, Status: {reply.Status}");

        await channel.ShutdownAsync();
    }
}

