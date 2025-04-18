using UserService.Contract.Services.User.Responses;

namespace UserService.Contract.Services.User.Queries;

public record GetMyInfoQuery(Guid UserId) : IQuery<Success<GetUserInfoResponse>>;