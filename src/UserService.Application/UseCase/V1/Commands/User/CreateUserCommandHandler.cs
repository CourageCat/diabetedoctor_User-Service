using UserService.Contract.Services.User;

namespace UserService.Application.UseCase.V1.Commands.User;

public sealed class CreateUserCommandHandler
    (IOptions<UserSetting> userSetting, IUnitOfWork unitOfWork)
    : ICommandHandler<CreateUserCommand>
{
    public async Task<Result> Handle(CreateUserCommand command, CancellationToken cancellationToken)
    {
        var user = MapToUser(command);

        unitOfWork.UserRepository.Add(user);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new Success(UserMessage.CreateUserSuccessfully.GetMessage().Code,
            UserMessage.CreateUserSuccessfully.GetMessage().Message));
    }

    private Domain.Models.User MapToUser(CreateUserCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);

        var url = userSetting.Value.AvatarDefaultUrl;

        var avatar = Image.Of(url);
        //var user = Domain.Models.User.Create(Guid.NewGuid(), command.Email, command.FullName, command.Gender, avatar);
        var user = new Domain.Models.User();
        return user;
    }
}