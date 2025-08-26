namespace UserService.Contract.Services.Users.Responses;

public record WalletResponse
{
    public double Balance { get; init; }
}