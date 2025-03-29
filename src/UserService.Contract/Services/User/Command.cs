namespace UserService.Contract.Services.User;

public record CreateUserCommand(string Email, string FullName, string Gender) : ICommand<Success<GetInfoUserResponse>>;

