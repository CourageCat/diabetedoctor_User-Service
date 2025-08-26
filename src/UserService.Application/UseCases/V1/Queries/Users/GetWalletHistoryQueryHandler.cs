using System.Text;
using UserService.Contract.Common.DomainErrors;
using UserService.Contract.Services.Users.Filters;
using UserService.Contract.Services.Users.Queries;
using UserService.Contract.Services.Users.Responses;

namespace UserService.Application.UseCases.V1.Queries.Users;

public sealed class GetWalletHistoryQueryHandler(ApplicationDbContext context) : IQueryHandler<GetWalletHistoryQuery, Success<WalletResponse>>
{
    public async Task<Result<Success<WalletResponse>>> Handle(GetWalletHistoryQuery query, CancellationToken cancellationToken)
    {
        var userFound =
            await context.PatientProfiles.FirstOrDefaultAsync(patient => patient.UserId == query.UserId,
                cancellationToken: cancellationToken);
        if (userFound is null)
        {
            if (query.Role.Equals(nameof(RoleType.Patient)))
            {
                return Result.Failure<Success<WalletResponse>>(PatientErrors.ProfileNotExist);
            }
            else
            {
                return Result.Failure<Success<WalletResponse>>(DoctorErrors.ProfileNotExist);
            }
        }

        var walletFound =
            await context.Wallets.FirstOrDefaultAsync(wallet => wallet.UserId == query.UserId, cancellationToken);

        var transactionQuery = context.WalletTransactions
            .AsSplitQuery();
        var cursorValues = new List<string>();
        if (query.Pagination.Cursor != null)
        {
            var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(query.Pagination.Cursor));
            cursorValues.AddRange(decoded.Split('|').ToList());
        }

        transactionQuery = await ApplyFilter(transactionQuery, query.Filters, cursorValues, userFound.Id);
        transactionQuery = ApplySorting(transactionQuery, query.Filters);
        var transactionsFoundAfterPagination =
            await transactionQuery.Take(query.Pagination.PageSize + 1).ToListAsync(cancellationToken);
        var hasNext = transactionsFoundAfterPagination.Count > query.Pagination.PageSize;
        var nextCursor = "";
        if (hasNext)
        {
            transactionsFoundAfterPagination.RemoveRange(query.Pagination.PageSize,
                transactionsFoundAfterPagination.Count - query.Pagination.PageSize);
            var lastTransaction = transactionsFoundAfterPagination.ToList()[^1];
            nextCursor =
                Convert.ToBase64String(
                    Encoding.UTF8.GetBytes($"{GetSortCursorValue(lastTransaction, query.Filters.SortBy)}|{lastTransaction.Id}"));
        }

        var transactionProjection = ApplyProjection(transactionsFoundAfterPagination).ToList();
        var transactions =
            CursorPagedResult<WalletTransactionResponse>.Create(transactionProjection, query.Pagination.PageSize,
                nextCursor, hasNext);
        var result = new WalletResponse()
        {
            Balance = walletFound is null ? 0 : walletFound.Revenue!.Value,
            Transactions = transactions,
        };
        return Result.Success(new Success<WalletResponse>(
            CarePlanTemplateMessages.GetAllCarePlanTemplatesSuccessfully.GetMessage().Code,
            CarePlanTemplateMessages.GetAllCarePlanTemplatesSuccessfully.GetMessage().Message,
            result));
    }

    private async Task<IQueryable<WalletTransaction>> ApplyFilter(
        IQueryable<WalletTransaction> query, GetWalletHistoryFilter filter, List<string> cursorValues,
        Guid userId)
    {
        // Always filter out deleted doctors
        query = query.Where(x =>
            x.Wallet.UserId == userId
            && x.IsDeleted == false);

        // Filter Cursor
        var isAsc = filter.SortDirection == SortDirectionEnum.Asc;
        if (cursorValues.Count != 0)
        {
            var isParseSecondCursorValueSuccess = Guid.TryParse(cursorValues[1], out Guid idInCursor);
            if (isParseSecondCursorValueSuccess)
            {
                if (filter.SortBy.ToLower().Equals("amount"))
                {
                    var isParseFirstCursorValueSuccess =
                        double.TryParse(cursorValues[0], out double amountInCursor);
                    if (isParseFirstCursorValueSuccess)
                    {
                        if (isAsc)
                        {
                            query = query.Where(x =>
                                x.Amount > amountInCursor ||
                                (x.Amount == amountInCursor && x.Id > idInCursor));
                        }
                        else
                        {
                            query = query.Where(x =>
                                x.Amount < amountInCursor ||
                                (x.Amount == amountInCursor && x.Id < idInCursor));
                        }
                    }
                }
                else if (filter.SortBy.ToLower().Equals("direction"))
                {
                    var isParseFirstCursorValueSuccess =
                        Enum.TryParse(cursorValues[0], out TransactionDirectionType directionInCursor);
                    if (isParseFirstCursorValueSuccess)
                    {
                        if (isAsc)
                        {
                            query = query.Where(x =>
                                x.Direction > directionInCursor ||
                                (x.Direction == directionInCursor && x.Id > idInCursor));
                        }
                        else
                        {
                            query = query.Where(x =>
                                x.Direction < directionInCursor ||
                                (x.Direction == directionInCursor && x.Id < idInCursor));
                        }
                    }
                }
                else
                {
                    var isParseFirstCursorValueSuccess =
                        DateTime.TryParse(cursorValues[0], out DateTime createdDateInCursor);
                    if (isParseFirstCursorValueSuccess)
                    {
                        if (isAsc)
                        {
                            query = query.Where(x =>
                                x.CreatedDate > createdDateInCursor ||
                                (x.CreatedDate == createdDateInCursor && x.Id > idInCursor));
                        }
                        else
                        {
                            query = query.Where(x =>
                                x.CreatedDate < createdDateInCursor ||
                                (x.CreatedDate == createdDateInCursor && x.Id > idInCursor));
                        }
                    }
                }
            }
        }

        // Search by Description
        if (!string.IsNullOrEmpty(filter.Search))
        {
            query = query.Where(x =>
                x.Description!.ToLower().Contains(filter.Search.ToLower()));
        }

        // Filter by Direction
        if (filter.Direction != null)
        {
            var directionFilter = filter.Direction.Value.ToEnum<TransactionDirectionEnum, TransactionDirectionType>();
            query = query.Where(x => x.Direction == directionFilter);
        }

        return query;
    }

    private IQueryable<WalletTransaction> ApplySorting(IQueryable<WalletTransaction> query,
        GetWalletHistoryFilter filter)
    {
        var isAsc = filter.SortDirection == SortDirectionEnum.Asc;
        query = filter.SortBy switch
        {
            "amount" => isAsc
                ? query.OrderBy(x => x.Amount).ThenByDescending(x => x.Id)
                : query.OrderByDescending(x => x.Amount).ThenByDescending(x => x.Id),
            "direction" => isAsc
                ? query.OrderBy(x => x.Direction).ThenByDescending(x => x.Id)
                : query.OrderByDescending(x => x.Direction).ThenByDescending(x => x.Id),
            _ => isAsc
                ? query.OrderBy(x => x.CreatedDate).ThenByDescending(x => x.Id)
                : query.OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.Id),
        };

        return query;
    }

    private IEnumerable<WalletTransactionResponse> ApplyProjection(IEnumerable<WalletTransaction> transactions)
    {
        return transactions
            .Select(transaction => new WalletTransactionResponse()
            {
                Id = transaction.Id.ToString(),
                Amount = transaction.Amount,
                Direction = transaction.Direction.ToEnum<TransactionDirectionType, TransactionDirectionEnum>(),
                BalanceAfterTransaction = transaction.BalanceAfterTransaction,
                Description = transaction.Description,
                CreatedDate = transaction.CreatedDate!.Value,
            });
    }

    private string GetSortCursorValue(WalletTransaction transaction, string sortBy)
    {
        var result = sortBy switch
        {
            "amount" => transaction.Amount.ToString(),
            "direction" => transaction.Direction.ToString()!,
            _ => transaction.CreatedDate.ToString()!,
        };
        return result;
    }
}