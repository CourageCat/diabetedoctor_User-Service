namespace UserService.Application.UseCases.V1.Commands;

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
        var url = userSetting.Value.AvatarDefaultUrl;

        var avatar = Image.Of(url);
        //var user = Domain.Models.User.Create(Guid.NewGuid(), command.Email, command.FullName, command.Gender, avatar);
        var user = new Domain.Models.User();
        return user;
    }
}