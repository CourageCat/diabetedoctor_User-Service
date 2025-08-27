using UserService.Contract.Common.Pagination;
using UserService.Contract.Services.ServicePackages.Responses;
using UserService.Contract.Services.Users.Filters;
using UserService.Contract.Services.Users.Responses;

namespace UserService.Contract.Services.Users.Queries;

public class GetWalletHistoryQuery : IQuery<Success<CursorPagedResult<WalletTransactionResponse>>>
{
    public Guid UserId { get; init; }
    public CursorPaginationRequest Pagination { get; init; } = null!;
    public GetWalletHistoryFilter Filters { get; init; } = null!;
}