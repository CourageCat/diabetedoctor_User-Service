using UserService.Contract.Common.Enums;
using UserService.Contract.Services.User.Commands;
using UserService.Contract.Services.User.Responses;

namespace UserService.Application.UseCases.V1.Commands.User;

public sealed class CreateUserCommandHandler
    : ICommandHandler<CreateUserCommand, Success<GetInfoUserResponse>>
{
    private readonly IOptions<UserSettings> _userSetting;
    private readonly IRepositoryBase<Domain.Models.User, Guid> _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateUserCommandHandler
        (IOptions<UserSettings> userSetting,
        IRepositoryBase<Domain.Models.User, Guid> userRepository,
        IUnitOfWork unitOfWork)
    {
        _userSetting = userSetting;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Success<GetInfoUserResponse>>> Handle
        (CreateUserCommand command, CancellationToken cancellationToken)
    {
        var user = MapToUser(command);

        // Lưu xuống Database
        _userRepository.Add(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Trả kết quả
        var userDto = user.Adapt<UserDto>();
        var response = new GetInfoUserResponse(userDto);

        return Result.Success(new Success<GetInfoUserResponse>(UserMessage.CreateUserSuccessfully.GetMessage().Code,
            UserMessage.CreateUserSuccessfully.GetMessage().Message, response));
    }

    private Domain.Models.User MapToUser(CreateUserCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        var url = _userSetting.Value.AvatarDefaultUrl;

        var id = command.UserId;
        var avatar = Image.Of(url);

        RoleType userRole = command.Role;

        Domain.Models.User? user = null;

        switch (userRole)
        {
            case RoleType.Patient:
                user = Domain.Models.User.CreateWithRolePatient(id, command.Email, command.FullName, Domain.Enums.GenderType.Male, avatar, DateTime.UtcNow);
                break;
            case RoleType.Doctor:
                user = Domain.Models.User.CreateWithRoleDoctor(id, command.Email, command.FullName, Domain.Enums.GenderType.Male, avatar, DateTime.UtcNow);
                break;
            case RoleType.Hospital:
                user = Domain.Models.User.CreateWithRoleHospital(id, command.Email, command.FullName, Domain.Enums.GenderType.Male, avatar, DateTime.UtcNow);
                break;
            case RoleType.Admin:
                break;
            default:
                throw new ArgumentException("Invalid role type");
        }

        return user;
    }
}