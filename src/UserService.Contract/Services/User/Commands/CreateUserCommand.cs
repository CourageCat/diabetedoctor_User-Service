using UserService.Contract.Services.User.Responses;

namespace UserService.Contract.Services.User.Commands;

public record CreateUserCommand(Guid UserId, string Email, string FullName, GenderType Gender) : ICommand<Success<GetInfoUserResponse>>;