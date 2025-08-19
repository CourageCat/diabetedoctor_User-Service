using UserService.Contract.Common.DomainErrors;
using UserService.Contract.Services.Patients.Queries;

namespace UserService.Application.UseCases.V1.Queries.Patients;

public sealed class CheckSessionRemainingQueryHandler(ApplicationDbContext context) : IQueryHandler<CheckSessionRemainingQuery, Success>
{
    public async Task<Result<Success>> Handle(CheckSessionRemainingQuery query, CancellationToken cancellationToken)
    {
        var userFound = await context.UserInfos.AnyAsync(user => user.Id == query.UserId, cancellationToken);
        if (!userFound)
        {
            return Result.Failure<Success>(PatientErrors.ProfileNotExist);
        }
        var walletFound = await context.Wallets.FirstOrDefaultAsync(wallet => wallet.UserId == query.UserId, cancellationToken);
        if (walletFound == null || walletFound.RemainingSessions == 0)
        {
            return Result.Failure<Success>(PatientErrors.ConsultationSessionsNotEnough);
        }

        return Result.Success(new Success("",""));
    }
}