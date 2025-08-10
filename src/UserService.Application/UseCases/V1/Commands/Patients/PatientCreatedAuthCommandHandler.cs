using StackExchange.Redis;
using UserService.Contract.Services.Patients.Commands;

namespace UserService.Application.UseCases.V1.Commands.Patients;

public sealed class PatientCreatedAuthCommandHandler : ICommandHandler<PatientCreatedAuthCommand, Success>
{
    private readonly IRepositoryBase<UserInfo, Guid>  _userRepository;

    public PatientCreatedAuthCommandHandler(IRepositoryBase<UserInfo, Guid> userRepository)
    {
        _userRepository = userRepository;
    }
    
    public async Task<Result<Success>> Handle(PatientCreatedAuthCommand command, CancellationToken cancellationToken)
    {
        var existedPhoneNumber = await 
            _userRepository.AnyAsync(user => user.PhoneNumber == command.PhoneNumber, cancellationToken);
        if (existedPhoneNumber)
        {
            throw new Exception("Phone number already exists");
        }
        var userAdded = UserInfo.CreateAuthPatient(command.UserId, command.PhoneNumber);
        _userRepository.Add(userAdded);
        return Result.Success(new Success("", ""));
    }
}