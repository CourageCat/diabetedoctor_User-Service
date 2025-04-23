namespace UserService.Contract.Services.User.Commands;
public record CreateUserCommand(string FullName, GenderDto Gender, Guid? UserId = null, string? Email = null) : ICommand;
