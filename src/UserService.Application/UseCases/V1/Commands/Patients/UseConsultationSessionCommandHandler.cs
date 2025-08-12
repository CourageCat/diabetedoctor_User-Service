using UserService.Contract.Common.DomainErrors;
using UserService.Contract.Services.Patients.Commands;

namespace UserService.Application.UseCases.V1.Commands.Patients;

public sealed class UseConsultationSessionCommandHandler : ICommandHandler<UseConsultationSessionCommand, Success>
{
    private readonly IRepositoryBase<UserInfo, Guid>  _userRepository;
    private readonly IRepositoryBase<Wallet, Guid> _walletRepository;

    public UseConsultationSessionCommandHandler(IRepositoryBase<UserInfo, Guid> userRepository, IRepositoryBase<Wallet, Guid> walletRepository)
    {
        _userRepository = userRepository;
        _walletRepository = walletRepository;
    }
    
    public async Task<Result<Success>> Handle(UseConsultationSessionCommand request, CancellationToken cancellationToken)
    {
        var userFound = await _userRepository.AnyAsync(user => user.Id == request.UserId, cancellationToken);
        if (!userFound)
        {
            return Result.Failure<Success>(PatientErrors.ProfileNotExist);
        }
        var walletFound = await _walletRepository.FindSingleAsync(wallet => wallet.UserId == request.UserId, cancellationToken);
        if (walletFound == null || walletFound.RemainingSessions == 0)
        {
            return Result.Failure<Success>(PatientErrors.ConsultationSessionsNotEnough);
        }
        walletFound.UseConsultation();
        return Result.Success(new Success(PatientMessages.UseConsultationSessionsSuccessfully.GetMessage().Code, PatientMessages.UseConsultationSessionsSuccessfully.GetMessage().Message));
    }
}