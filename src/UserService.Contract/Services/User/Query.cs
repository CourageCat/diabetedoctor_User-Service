namespace UserService.Contract.Services.User;

public record GetInfoUserByEmailQuery(string Email)
  : IQuery<Success<GetInfoUserResponse>>;