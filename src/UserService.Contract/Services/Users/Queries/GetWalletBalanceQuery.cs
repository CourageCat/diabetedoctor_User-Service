using UserService.Contract.Services.Users.Responses;

namespace UserService.Contract.Services.Users.Queries;

public record GetWalletBalanceQuery : IQuery<Success<WalletResponse>>
{
    public Guid UserId { get; init; }
    public string Role { get; init; } = string.Empty;
}