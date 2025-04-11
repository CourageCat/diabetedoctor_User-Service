using UserService.Contract.Services.User.Responses;

namespace UserService.Contract.Services.User.Queries;

public record GetInfoUserByIdQuery
    (Guid UserId) : IQuery<Success<GetInfoUserResponse>>;