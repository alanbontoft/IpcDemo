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
            Console.WriteLine("Usage: IpcClient [command] [value] [data array]");
            Console.WriteLine("Example: IpcClient 1 20.0 1 2 3");
            return;
        }

        var command = (IpcDemo.CommandType)Int32.Parse(args[0]);
        var value = double.Parse(args[1]);

        var datasize = args.Length - 2;

        var msg = new MsgRequest
        {
            Command = command,
            Value = value
        };

        // add array data to message
        for (int i=0; i<datasize; i++) { msg.Data.Add(Int32.Parse(args[i + 2])); }

        var channel = new Channel(Target, ChannelCredentials.Insecure);
        var client = new IpcService.IpcServiceClient(channel);

        var reply = await client.ExecuteAsync(msg);

        Console.WriteLine($"Reply from server: {reply.Message}, Status: {reply.Status}, Value: {reply.Value}");

        await channel.ShutdownAsync();
    }
}

