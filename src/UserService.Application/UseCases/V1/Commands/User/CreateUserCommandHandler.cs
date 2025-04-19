using UserService.Contract.Services.User.Commands;
using UserService.Contract.Services.User.Responses;

namespace UserService.Application.UseCases.V1.Commands.User;

public sealed class CreateUserCommandHandler
    : ICommandHandler<CreateUserCommand, Success<GetUserInfoResponse>>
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

    public async Task<Result<Success<GetUserInfoResponse>>> Handle
        (CreateUserCommand command, CancellationToken cancellationToken)
    {
        var user = MapToUser(command);

        _userRepository.Add(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Trả kết quả
        var userDto = new UserDto(user.Id, user.FullName, new ImageDto(user.Avatar.PublicUrl), null);
        var response = new GetUserInfoResponse(userDto);

        return Result.Success(new Success<GetUserInfoResponse>(UserMessages.CreateUserSuccessfully.GetMessage().Code,
            UserMessages.CreateUserSuccessfully.GetMessage().Message, response));
    }

    private Domain.Models.User MapToUser(CreateUserCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        var url = _userSetting.Value.AvatarDefaultUrl;

        var id = command.UserId;
        var avatar = Image.Of(url);
        var user = Domain.Models.User.Create(command.FullName, avatar, id);
        return user;
    }
}