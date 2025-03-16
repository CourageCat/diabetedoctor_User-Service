namespace UserService.Contract.Services.User;

public static class Command
{
    public record CreateUserCommand(string Email, string FullName, string Gender) : ICommand;
}
