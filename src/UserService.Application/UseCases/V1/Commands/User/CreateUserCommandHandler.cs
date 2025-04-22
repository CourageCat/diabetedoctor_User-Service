using UserService.Contract.Services.User.Commands;

namespace UserService.Application.UseCases.V1.Commands.User;

public sealed class CreateUserCommandHandler
    : ICommandHandler<CreateUserCommand>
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

    public async Task<Result> Handle
        (CreateUserCommand command, CancellationToken cancellationToken)
    {
        var user = MapToUser(command);

        // Lưu xuống Database
        _userRepository.Add(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new Success(UserMessages.CreateUserSuccessfully.GetMessage().Code,
            UserMessages.CreateUserSuccessfully.GetMessage().Message));
    }

    private Domain.Models.User MapToUser(CreateUserCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        var url = _userSetting.Value.AvatarDefaultUrl;

        var userId = command.UserId;
        var avatar = Image.Of(url);

        var user = Domain.Models.User.Create
            (command.FullName, avatar, email: command.Email, id: userId);

        return user;
    }
}
