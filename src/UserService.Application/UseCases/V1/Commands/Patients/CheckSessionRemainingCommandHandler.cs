using UserService.Contract.Common.DomainErrors;
using UserService.Contract.Services.Patients.Commands;
using UserService.Contract.Services.Patients.Responses;

namespace UserService.Application.UseCases.V1.Commands.Patients;

public sealed class CheckSessionRemainingCommandHandler : IQueryHandler<CheckSessionRemainingCommand, Success<CheckSessionRemainingResponse>>
{
    private readonly IRepositoryBase<UserInfo, Guid> _userRepository;
    private readonly IUserPackageRepository _userPackageRepository;

    public CheckSessionRemainingCommandHandler(IRepositoryBase<UserInfo, Guid> userRepository, IUserPackageRepository userPackageRepository)
    {
        _userRepository = userRepository;
        _userPackageRepository = userPackageRepository;
    }

    public async Task<Result<Success<CheckSessionRemainingResponse>>> Handle(CheckSessionRemainingCommand command,
        CancellationToken cancellationToken)
    {
        var userFound = await _userRepository.FindSingleAsync(user => user.Id == command.UserId, false, cancellationToken);
        if (userFound is null)
        {
            return Result.Failure<Success<CheckSessionRemainingResponse>>(PatientErrors.ProfileNotExist);
        }

        var firstActivePackage = await _userPackageRepository.GetFirstPackageAsync(command.UserId, true, cancellationToken);
        UserPackage? firstNotActivePackage = null;
        CheckSessionRemainingResponse result;
        // Package is active but remaining session is 0
        if (firstActivePackage is null || firstActivePackage.RemainingSessions == 0)
        {
            firstNotActivePackage = await _userPackageRepository.GetFirstPackageAsync(command.UserId, false, cancellationToken);
            if (firstNotActivePackage is null)
            {
                return Result.Failure<Success<CheckSessionRemainingResponse>>(PatientErrors
                    .ConsultationSessionsNotEnough);
            }

            firstNotActivePackage.SetActive();
            _userPackageRepository.Update(firstNotActivePackage);
            result = new CheckSessionRemainingResponse()
            {
                Price = firstNotActivePackage.ConsultationFee,
                UserPackageId = firstNotActivePackage.Id,
            };
        }
        else
        {
            result = new CheckSessionRemainingResponse()
            {
                Price = firstActivePackage.ConsultationFee,
                UserPackageId = firstActivePackage.Id,
            };
        }

        return Result.Success(new Success<CheckSessionRemainingResponse>("", "", result));
    }
}