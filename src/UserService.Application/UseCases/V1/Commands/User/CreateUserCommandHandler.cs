using UserService.Contract.Services.User.Commands;
using UserService.Contract.Services.User.Events;

namespace UserService.Application.UseCases.V1.Commands.User;

public sealed class CreateUserCommandHandler
    : ICommandHandler<CreateUserCommand>
{
    private readonly IOptions<UserSettings> _userSetting;
    private readonly IRepositoryBase<Domain.Models.User, Guid> _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPublisher _publisher;

    public CreateUserCommandHandler
        (IOptions<UserSettings> userSetting,
        IRepositoryBase<Domain.Models.User, Guid> userRepository,
        IUnitOfWork unitOfWork,
        IPublisher publisher)
    {
        _userSetting = userSetting;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _publisher = publisher;
    }

    public async Task<Result> Handle
        (CreateUserCommand command, CancellationToken cancellationToken)
    {
        var user = MapToUser(command);

        // Lưu xuống Database
        _userRepository.Add(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var userCreatedEvent = new UserCreatedEvent(Guid.NewGuid(), user.FullName, user.Avatar.PublicUrl, user.Id);

        await Task.WhenAll(
            _publisher.Publish(userCreatedEvent, cancellationToken)
        );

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
