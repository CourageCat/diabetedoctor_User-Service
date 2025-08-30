using UserService.Contract.Common.DomainErrors;
using UserService.Contract.Services.Patients.Commands;

namespace UserService.Application.UseCases.V1.Commands.Patients;

public sealed class UseConsultationSessionCommandHandler : ICommandHandler<UseConsultationSessionCommand, Success>
{
    private readonly IRepositoryBase<UserInfo, Guid> _userRepository;
    private readonly IUserPackageRepository _userPackageRepository;

    public UseConsultationSessionCommandHandler(IRepositoryBase<UserInfo, Guid> userRepository,
        IUserPackageRepository userPackageRepository)
    {
        _userRepository = userRepository;
        _userPackageRepository = userPackageRepository;
    }

    public async Task<Result<Success>> Handle(UseConsultationSessionCommand command,
        CancellationToken cancellationToken)
    {
        var userFound = await _userRepository.AnyAsync(user => user.Id == command.UserId, cancellationToken);
        if (!userFound)
        {
            throw new Exception("Không tìm thấy người dùng này!");
        }

        // Fetch all active packages
        var firstActivePackages = (await _userPackageRepository.FindAllAsync(
            up => up.UserId == command.UserId && up.Status == PackageStatusType.Active && up.RemainingSessions > 0,
            cancellationToken)).OrderBy(p => p.CreatedDate).FirstOrDefault();
        if (firstActivePackages is null)
        {
            throw new Exception("Số lượt tư vấn không đủ!");
        }
        firstActivePackages.ReduceSession();
        // If remaining sessions of old package is 0 then active the recent package 
        if (firstActivePackages.RemainingSessions == 0)
        {
            var firstNotActivePackage = await _userPackageRepository
                .GetFirstPackageAsync(command.UserId, false, cancellationToken);

            if (firstNotActivePackage is not null)
            {
                var expiredDate = DateTime.UtcNow.AddDays(firstNotActivePackage.Durations.Days);
                firstNotActivePackage.SetActive(expiredDate);
                _userPackageRepository.Update(firstNotActivePackage);
            }
        }
        _userPackageRepository.Update(firstActivePackages);
        return Result.Success(new Success("", ""));
    }
}