using UserService.Contract.Common.DomainErrors;
using UserService.Contract.Services.Users.Queries;
using UserService.Contract.Services.Users.Responses;

namespace UserService.Application.UseCases.V1.Queries.Users;

public sealed class GetWalletBalanceQueryHandler(ApplicationDbContext context) : IQueryHandler<GetWalletBalanceQuery, Success<WalletResponse>>
{
    public async Task<Result<Success<WalletResponse>>> Handle(GetWalletBalanceQuery query, CancellationToken cancellationToken)
    {
        var userFound =
            await context.UserInfos.FirstOrDefaultAsync(user => user.Id == query.UserId,
                cancellationToken: cancellationToken);
        if (userFound is null)
        {
            return Result.Failure<Success<WalletResponse>>(UserErrors.UserNotFound);
        }

        var walletFound =
            await context.Wallets.FirstOrDefaultAsync(wallet => wallet.UserId == query.UserId, cancellationToken);
        var result = new WalletResponse()
        {
            Balance = walletFound?.Revenue ?? 0
        };
        return Result.Success(new Success<WalletResponse>(UserMessages.GetWalletBalanceSuccessfully.GetMessage().Code, UserMessages.GetWalletBalanceSuccessfully.GetMessage().Message, result));
    }
}