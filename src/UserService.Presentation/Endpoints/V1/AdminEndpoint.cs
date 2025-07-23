using UserService.Contract.Attributes;
using UserService.Contract.Common.Pagination;
using UserService.Contract.Infrastructure;
using UserService.Contract.Services.Admins.Commands;
using UserService.Contract.Services.Admins.Filters;
using UserService.Contract.Services.Admins.Queries;
using UserService.Contract.Services.Hospitals.Filteres;
using UserService.Contract.Services.Hospitals.Queries;
using UserService.Presentation.Extensions;

namespace UserService.Presentation.Endpoints.V1;

public static class AdminEndpoint
{
    public const string ApiName = "admins";
    private const string BaseUrl = $"/api/v{{version:apiVersion}}/{ApiName}";
    
    public static IVersionedEndpointRouteBuilder MapAdminApiV1(this IVersionedEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup(BaseUrl).HasApiVersion(1);
        group.MapPost("hospitalstaffs", HandleCreateHospitalStaffAsync)
            .WithMetadata(new RequireRolesAttribute("SystemAdmin"));
        group.MapGet("me/hospitalstaffs", HandleGetAllHospitalStaffsByAdminAsync)
            .WithMetadata(new RequireRolesAttribute("SystemAdmin"));
        group.MapPost("/hospitals", HandleCreateHospitalAsync)
            .WithMetadata(new RequireRolesAttribute("SystemAdmin"));
        group.MapGet("me/hospitals", HandleGetAllHospitalsByAdminAsync)
            .WithMetadata(new RequireRolesAttribute("SystemAdmin"));
        group.DisableAntiforgery();
        
        return builder;
    }
    
    private static async Task<IResult> HandleCreateHospitalStaffAsync(
        ISender sender,
        IUserContext context,
        [FromBody] CreateHospitalStaffCommand request)
    {
        _ = Guid.TryParse(context.UserId, out var userId);
        var command = request with { AdminId = userId };
        var result = await sender.Send(command);
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
    
    private static async Task<IResult> HandleGetAllHospitalStaffsByAdminAsync(ISender sender, IUserContext context, 
        [AsParameters] OffsetPaginationRequest offsetPaginationRequest,
        [AsParameters] GetAllHospitalStaffsByAdminFilter filter)
    {
        _ = Guid.TryParse(context.UserId, out var userId);
        var query = new GetAllHospitalStaffsByAdminQuery()
        {
            AdminId = userId,
            Pagination = offsetPaginationRequest,
            Filter = filter
        };
        var result = await sender.Send(query);
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
    
    private static async Task<IResult> HandleCreateHospitalAsync(
        ISender sender,
        IUserContext context,
        [FromBody] CreateHospitalCommand request)
    {
        _ = Guid.TryParse(context.UserId, out var userId);
        var command = request with { AdminId = userId };
        var result = await sender.Send(command);
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
    
    private static async Task<IResult> HandleGetAllHospitalsByAdminAsync(ISender sender, IUserContext context, 
        [AsParameters] OffsetPaginationRequest offsetPaginationRequest,
        [AsParameters] GetAllHospitalsByAdminFilter filter)
    {
        _ = Guid.TryParse(context.UserId, out var userId);
        var query = new GetAllHospitalsByAdminQuery()
        {
            AdminId = userId,
            Pagination = offsetPaginationRequest,
            Filter = filter
        };
        var result = await sender.Send(query);
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
}