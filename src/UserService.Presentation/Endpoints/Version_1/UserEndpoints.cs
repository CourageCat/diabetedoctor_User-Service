using Asp.Versioning.Builder;
using Microsoft.AspNetCore.Builder;

namespace UserService.Presentation.Endpoints.Version_1;

public static class UserEndpoints
{
    private const string BaseUrl = "/api/v{version:apiVersion}/users";
    
    public static IVersionedEndpointRouteBuilder MapUserApiV1(this IVersionedEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup(BaseUrl).HasApiVersion(1);
 
        group.MapGet(string.Empty, () => "Cho vy");
        // group.MapGet("get-user", HandleGetUserByEmailAsync);
 
        return builder;
    }
    
    
}