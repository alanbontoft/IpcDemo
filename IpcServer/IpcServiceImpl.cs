using System.Threading.Tasks;
using Grpc.Core;
using IpcDemo;

public class IpcServiceImpl : IpcService.IpcServiceBase
{
    public override Task<MsgReply> MsgExchange(MsgRequest request, ServerCallContext context)
    {
        Console.WriteLine($"Received from client: {request.Name}, Temperature: {request.Temperature}, Location: {request.Location}");

        return Task.FromResult(new MsgReply
        {
            Message = $"OK",
            Status = 0
        });
    }
}
