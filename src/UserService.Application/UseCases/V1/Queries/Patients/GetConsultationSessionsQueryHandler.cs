using UserService.Contract.Common.DomainErrors;
using UserService.Contract.Services.Patients.Queries;

namespace UserService.Application.UseCases.V1.Queries.Patients;

public sealed class GetConsultationSessionsQueryHandler(ApplicationDbContext context) : IQueryHandler<GetConsultationSessionsQuery, Success<int>>
{
    public async Task<Result<Success<int>>> Handle(GetConsultationSessionsQuery request, CancellationToken cancellationToken)
    {
        var userFound = await context.UserInfos.AnyAsync(user => user.Id == request.UserId,  cancellationToken);
        if (!userFound)
        {
            return Result.Failure<Success<int>>(PatientErrors.ProfileNotExist);
        }
        var walletFound = await context.Wallets.FirstOrDefaultAsync(wallet => wallet.UserId == request.UserId, cancellationToken);
        var response = walletFound is not null ? walletFound.RemainingSessions : 0;
        return Result.Success(new Success<int>(PatientMessages.GetConsultationSessionsSuccessfully.GetMessage().Code, PatientMessages.GetConsultationSessionsSuccessfully.GetMessage().Message, response!.Value));
    }
}