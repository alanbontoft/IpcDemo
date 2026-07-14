using System.Threading.Tasks;
using Grpc.Core;
using IpcDemo;



public class IpcServiceImpl : IpcService.IpcServiceBase
{
    private int _status = 0;
    private double _setpoint = 0.0;

    public override Task<MsgReply> Execute(MsgRequest request, ServerCallContext context)
    {
        Console.WriteLine($"Received from client: {request.Command}, Value: {request.Value}, Data Size: {request.Data.Count}");

        switch (request.Command)
        {
            case CommandType.ReadValue:
                return Task.FromResult(new MsgReply
                {
                    Message = $"Current value: {_setpoint}",
                    Status = _status,
                    Value = _setpoint
                });

            case CommandType.SetValue:
                _setpoint = request.Value;
                return Task.FromResult(new MsgReply
                {
                    Message = $"Setpoint updated to: {_setpoint}",
                    Status = _status,
                    Value = _setpoint
                });

            case CommandType.IncreaseValue:
                _setpoint += request.Value;
                return Task.FromResult(new MsgReply
                {
                    Message = $"Setpoint increased to: {_setpoint}",
                    Status = _status,
                    Value = _setpoint
                });

            case CommandType.DecreaseValue:
                _setpoint -= request.Value;
                return Task.FromResult(new MsgReply
                {
                    Message = $"Setpoint decreased to: {_setpoint}",
                    Status = _status,
                    Value = _setpoint
                });

            default:
                return Task.FromResult(new MsgReply
                {
                    Message = $"Unknown command: {request.Command}",
                    Status = _status,
                    Value = _setpoint
                });
        }


    }
}
