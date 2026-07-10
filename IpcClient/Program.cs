using System;
using System.Threading.Tasks;
using Grpc.Core;
using IpcDemo;

class Program
{
    static async Task Main(string[] args)
    {
        const string Target = "localhost:50051";

        if (args.Length < 2)
        {
            Console.WriteLine("Usage: IpcClient [command] [value]");
            Console.WriteLine("Example: IpcClient 1 20.0");
            return;
        }

        var command = (IpcDemo.CommandType)Int32.Parse(args[0]);
        var value = double.Parse(args[1]);

        var channel = new Channel(Target, ChannelCredentials.Insecure);
        var client = new IpcService.IpcServiceClient(channel);

        var reply = await client.ExecuteAsync(new MsgRequest
        {
            Command = command,
            Value = value,
        });

        Console.WriteLine($"Reply from server: {reply.Message}, Status: {reply.Status}, Value: {reply.Value}");

        await channel.ShutdownAsync();
    }
}

