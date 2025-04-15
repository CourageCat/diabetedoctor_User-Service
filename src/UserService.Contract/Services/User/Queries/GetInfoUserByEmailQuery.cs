using UserService.Contract.Services.User.Responses;

namespace UserService.Contract.Services.User.Queries;

public record GetInfoUserByEmailQuery(string Email)
  : IQuery<Success<GetInfoUserResponse>>;