namespace UserService.Contract.Services.Commands;

public record CreateUserCommand(string Email, string FullName, string Gender) : ICommand;
