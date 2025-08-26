namespace UserService.Contract.Services.Users.Filters;

public class GetWalletHistoryFilter
{
    public string? Search { get; init; }
    public TransactionDirectionEnum? Direction { get; init; }
    public string SortBy { get; init; } = string.Empty;
    public SortDirectionEnum SortDirection { get; init; } = SortDirectionEnum.Asc;
}