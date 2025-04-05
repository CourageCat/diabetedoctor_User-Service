namespace UserService.Contract.Services.User;

public record CreateUserCommand(Guid UserId, string Email, string FullName, GenderType Gender) : ICommand<Success<GetInfoUserResponse>>;