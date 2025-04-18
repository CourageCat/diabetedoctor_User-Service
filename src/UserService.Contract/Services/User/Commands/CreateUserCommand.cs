using UserService.Contract.Services.User.Responses;

namespace UserService.Contract.Services.User.Commands;

public record CreateUserCommand(Guid UserId, string FullName) 
    : ICommand<Success<GetUserInfoResponse>>;