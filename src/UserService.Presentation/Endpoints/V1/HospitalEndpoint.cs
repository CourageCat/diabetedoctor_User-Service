using UserService.Contract.Attributes;
using UserService.Contract.Common.Pagination;
using UserService.Contract.Infrastructure;
using UserService.Contract.Services.Doctors.Commands;
using UserService.Contract.Services.Doctors.Filters;
using UserService.Contract.Services.Doctors.Queries;
using UserService.Presentation.Extensions;

namespace UserService.Presentation.Endpoints.V1;

public static class HospitalEndpoint
{
    public const string ApiName = "hospitals";
    private const string BaseUrl = $"/api/v{{version:apiVersion}}/{ApiName}";

    public static IVersionedEndpointRouteBuilder MapHospitalApiV1(this IVersionedEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup(BaseUrl).HasApiVersion(1);
        
        group.DisableAntiforgery();
        
        group.MapPost("doctors", HandleCreateDoctorProfileAsync)
              .WithMetadata(new RequireRolesAttribute("HospitalStaff"));
        group.MapGet("me/doctors", HandleGetAllDoctorsByStaffAsync)
            .WithMetadata(new RequireRolesAttribute("HospitalStaff"));
        
        return builder;
    }

    private static async Task<IResult> HandleCreateDoctorProfileAsync(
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
}