using UserService.Contract.Attributes;
using UserService.Contract.Common.Pagination;
using UserService.Contract.Infrastructure;
using UserService.Contract.Services.Admins.Queries;
using UserService.Contract.Services.Hospitals.Filteres;
using UserService.Contract.Services.Hospitals.Queries;
using UserService.Contract.Services.HospitalStaffs.Commands;
using UserService.Contract.Services.HospitalStaffs.Filters;
using UserService.Contract.Services.HospitalStaffs.Queries;
using UserService.Presentation.Extensions;

namespace UserService.Presentation.Endpoints.V1;

public static class HospitalStaffEndpoint
{
    public const string ApiName = "hospitalstaffs";
    private const string BaseUrl = $"/api/v{{version:apiVersion}}/{ApiName}";
    
    public static IVersionedEndpointRouteBuilder MapHospitalStaffApiV1(this IVersionedEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup(BaseUrl).HasApiVersion(1);
        group.MapPost("doctors", HandleCreateDoctorAsync)
            .WithMetadata(new RequireRolesAttribute("HospitalStaff"));
        group.MapGet("me/doctors", HandleGetAllDoctorsByStaffAsync)
            .WithMetadata(new RequireRolesAttribute("HospitalStaff"));
        group.MapGet("{hospitalStaffId}", HandleGetHospitalStaffByIdAsync)
            .WithMetadata(new RequireRolesAttribute("SystemAdmin"));
        group.DisableAntiforgery();
        
        return builder;
    }
    
    private static async Task<IResult> HandleCreateDoctorAsync(
        ISender sender,
        IUserContext context,
        [FromBody] CreateDoctorCommand request)
    {
        _ = Guid.TryParse(context.UserId, out var userId);
        var command = request with { HospitalStaffId = userId };
        var result = await sender.Send(command);
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
    
    private static async Task<IResult> HandleGetAllDoctorsByStaffAsync(ISender sender, IUserContext context, 
        [AsParameters] OffsetPaginationRequest offsetPaginationRequest,
        [AsParameters] GetAllDoctorsByStaffFilter filter)
    {
        _ = Guid.TryParse(context.UserId, out var userId);
        var query = new GetAllDoctorsByStaffQuery()
        {
            HospitalStaffId = userId,
            Pagination = offsetPaginationRequest,
            Filter = filter
        };
        var result = await sender.Send(query);
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
    
    private static async Task<IResult> HandleGetHospitalStaffByIdAsync(ISender sender, IUserContext context, 
        Guid hospitalStaffId)
    {
        var query = new GetHospitalStaffByIdQuery()
        {
            HospitalStaffId = hospitalStaffId
        };
        var result = await sender.Send(query);
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
}