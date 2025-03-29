using UserService.Contract.DTOs.UserDTOs;
using UserService.Contract.Services.User;

namespace UserService.Application.UseCase.V1.Commands.User;

public sealed class CreateUserCommandHandler
    (IOptions<UserSetting> userSetting, IUnitOfWork unitOfWork)
    : ICommandHandler<CreateUserCommand, Success<GetInfoUserResponse>>
{
    public async Task<Result<Success<GetInfoUserResponse>>> Handle(CreateUserCommand command, CancellationToken cancellationToken)
    {
        var user = MapToUser(command);

        unitOfWork.UserRepository.Add(user);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var userDto = user.Adapt<UserDTO>();
        var response = new GetInfoUserResponse(userDto);

        return Result.Success(new Success<GetInfoUserResponse>(UserMessage.CreateUserSuccessfully.GetMessage().Code,
            UserMessage.CreateUserSuccessfully.GetMessage().Message, response));
    }

    private Domain.Models.User MapToUser(CreateUserCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        var url = userSetting.Value.AvatarDefaultUrl;

        var id = Guid.NewGuid();
        var avatar = Image.Of(url);
        var user = Domain.Models.User.Create(id, command.Email, command.FullName, Domain.Enums.GenderType.Male, avatar, DateTime.UtcNow);
        return user;
    }
}