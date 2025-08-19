using UserService.Contract.Attributes;
using UserService.Contract.Common.Pagination;
using UserService.Contract.Infrastructure;
using UserService.Contract.Services.Doctors.Filters;
using UserService.Contract.Services.Doctors.Queries;
using UserService.Contract.Services.Moderators.Filters;
using UserService.Contract.Services.Moderators.Queries;
using UserService.Contract.Services.PackageTypes.Commands;
using UserService.Contract.Services.PackageTypes.Filters;
using UserService.Contract.Services.PackageTypes.Queries;
using UserService.Presentation.Extensions;

namespace UserService.Presentation.Endpoints.V1;

public static class PackageTypeEndpoint
{
    public const string ApiName = "package_types";
    private const string BaseUrl = $"/user-service/api/v{{version:apiVersion}}/{ApiName}";
    
    public static IVersionedEndpointRouteBuilder MapPackageTypeApiV1(this IVersionedEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup(BaseUrl).HasApiVersion(1);
        group.DisableAntiforgery();
        
        group.MapPost("", HandleCreatePackageTypeAsync)
            .WithMetadata(new RequireRolesAttribute("SystemAdmin"));
        group.MapGet("", HandleGetAllPackageTypesAsync)
            .WithMetadata(new RequireRolesAttribute("SystemAdmin", "Patient", "Doctor"));
        
        return builder;
    }
    
    private static async Task<IResult> HandleGetAllPackageTypesAsync(ISender sender, IUserContext context, 
        [AsParameters] CursorPaginationRequest cursorPaginationRequest,
        [AsParameters] GetAllPackageTypesFilter filters)
    {
        var userIdHeader = context.UserId;
        if (string.IsNullOrWhiteSpace(userIdHeader) || !Guid.TryParse(userIdHeader, out var userId))
            return Results.Unauthorized();        
        var query = new GetAllPackageTypesQuery()
        {
            Pagination = cursorPaginationRequest,
            Filters = filters
        };
        var result = await sender.Send(query);
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
    
    private static async Task<IResult> HandleCreatePackageTypeAsync(
        ISender sender,
        IUserContext context,
        [FromBody] CreatePackageTypeCommand request)
    {
        var userIdHeader = context.UserId;
        if (string.IsNullOrWhiteSpace(userIdHeader) || !Guid.TryParse(userIdHeader, out var userId))
            return Results.Unauthorized();
        var command = request with { AdminId = userId };
        var result = await sender.Send(command);
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
}