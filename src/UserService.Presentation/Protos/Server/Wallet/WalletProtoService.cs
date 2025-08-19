using Grpc.Core;
using UserService.Contract.Services.Patients.Commands;
using UserService.Contract.Services.Patients.Queries;
using UserService.Presentation.Protos.Server.Wallet;

namespace UserService.Presentation.Protos.Server.Wallet;
public class WalletProtoService(ISender sender) : Wallet.WalletBase
{
    public override async Task<CheckSessionRemainingResponse> CheckSessionRemaining(CheckSessionRemainingRequest request, ServerCallContext context)
    {
        var userIdHeader = request.UserId;
        if (string.IsNullOrWhiteSpace(userIdHeader) || !Guid.TryParse(userIdHeader, out var userId))
            return await Task.FromResult(new CheckSessionRemainingResponse
            {
                IsSuccess = false
            });
        var command = new CheckSessionRemainingQuery()
        {
            UserId = userId
        };
        var result = await sender.Send(command);
        var response = new CheckSessionRemainingResponse
        {
            IsSuccess = result.IsSuccess,
        };
        return await Task.FromResult(response);
    }
}
