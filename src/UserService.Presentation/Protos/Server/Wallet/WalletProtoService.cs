using Grpc.Core;
using UserService.Contract.Services.Patients.Commands;
using UserService.Presentation.Protos.Server.Wallet;

namespace UserService.Presentation.Protos.Server.Wallet;
public class WalletProtoService(ISender sender) : Wallet.WalletBase
{
    public override async Task<DecreaseSessionResponse> DecreaseSession(DecreaseSessionRequest request, ServerCallContext context)
    {
        var userIdHeader = request.UserId;
        if (string.IsNullOrWhiteSpace(userIdHeader) || !Guid.TryParse(userIdHeader, out var userId))
            return await Task.FromResult(new DecreaseSessionResponse
            {
                IsSuccess = false
            });
        var command = new UseConsultationSessionCommand
        {
            UserId = userId
        };
        var result = await sender.Send(command);
        var response = new DecreaseSessionResponse
        {
            IsSuccess = result.IsSuccess,
        };
        return await Task.FromResult(response);
    }
}
