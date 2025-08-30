using UserService.Contract.Common.DomainErrors;
using UserService.Contract.Services.Patients.Commands;
using UserService.Contract.Services.Patients.Responses;

namespace UserService.Application.UseCases.V1.Commands.Patients;

public sealed class
    CheckSessionRemainingCommandHandler : IQueryHandler<CheckSessionRemainingCommand,
    Success<CheckSessionRemainingResponse>>
{
    private readonly IRepositoryBase<UserInfo, Guid> _userRepository;
    private readonly IUserPackageRepository _userPackageRepository;

    public CheckSessionRemainingCommandHandler(IRepositoryBase<UserInfo, Guid> userRepository,
        IUserPackageRepository userPackageRepository)
    {
        _userRepository = userRepository;
        _userPackageRepository = userPackageRepository;
    }

    public async Task<Result<Success<CheckSessionRemainingResponse>>> Handle(
        CheckSessionRemainingCommand command,
        CancellationToken cancellationToken)
    {
        var userFound = await _userRepository.FindSingleAsync(
            user => user.Id == command.UserId, false, cancellationToken);

        if (userFound is null)
        {
            return Result.Failure<Success<CheckSessionRemainingResponse>>(
                PatientErrors.ProfileNotExist);
        }

        // Fetch first active package
        var firstActivePackages = (await _userPackageRepository.FindAllAsync(
            up => up.UserId == command.UserId && up.Status == PackageStatusType.Active && up.RemainingSessions > 0,
            cancellationToken)).OrderBy(p => p.CreatedDate).FirstOrDefault();

        if (firstActivePackages == null)
        {
            return Result.Failure<Success<CheckSessionRemainingResponse>>(
                PatientErrors.ConsultationSessionsNotEnough);
        }

        var result = new CheckSessionRemainingResponse
        {
            Price = firstActivePackages.ConsultationFee,
            UserPackageId = firstActivePackages.Id
        };

        return Result.Success(
            new Success<CheckSessionRemainingResponse>(
                "",
                "",
                result));
    }
}