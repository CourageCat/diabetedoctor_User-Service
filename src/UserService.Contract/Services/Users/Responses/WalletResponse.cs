namespace UserService.Contract.Services.Users.Responses;

public record WalletResponse
{
    public string Id { get; init; } = string.Empty;
    public string UserId { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public double Price { get; init; }
    public int Sessions { get; init; }
    public int DurationInMonths { get; init; } 
    public bool IsActive { get; init; }
    public DateTime CreatedDate { get; init; }
}