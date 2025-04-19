using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace UserService.Infrastructure.Services;

public class UserContext : IUserContext
{
    private readonly ClaimsPrincipal _user;

    public UserContext(IHttpContextAccessor accessor)
    {
        _user = accessor.HttpContext?.User ?? new ClaimsPrincipal();
    }

    public string? UserId => _user.FindFirstValue(AuthConstants.UserId);
    public string? Role => _user.FindFirstValue(ClaimTypes.Role);
}
