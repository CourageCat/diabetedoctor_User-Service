using UserService.Contract.Services.Responses;

namespace UserService.Contract.Services.Queries;

public record GetInfoUserByEmailQuery(string Email)
    : IQuery<Success<GetInfoUserResponse>>;