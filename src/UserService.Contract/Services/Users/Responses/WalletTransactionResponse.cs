namespace UserService.Contract.Services.Users.Responses;

public record WalletTransactionResponse
{
    public string Id { get; init; } = string.Empty;
    public double Amount { get; init; }
    public TransactionDirectionEnum Direction { get; init; }
    public double BalanceAfterTransaction { get; init; }
    public string? Description { get; init; }
    public DateTime CreatedDate { get; init; }
}