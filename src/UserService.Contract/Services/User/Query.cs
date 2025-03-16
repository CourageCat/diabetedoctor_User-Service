using UserService.Contract.Services.Responses;

namespace UserService.Contract.Services.User;

public static class Query
{
    public record GetInfoUserByEmailQuery(string Email)
    : IQuery<Success<GetInfoUserResponse>>;
}
