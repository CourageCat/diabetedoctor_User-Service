using UserService.Contract.Attributes;
using UserService.Contract.Common.Pagination;
using UserService.Contract.Infrastructure;
using UserService.Contract.Services.Doctors.Commands;
using UserService.Contract.Services.Doctors.Filters;
using UserService.Contract.Services.Doctors.Queries;
using UserService.Presentation.Extensions;

namespace UserService.Presentation.Endpoints.V1;

public static class DoctorEndpoint
{
    public const string ApiName = "doctors";
    private const string BaseUrl = $"/api/v{{version:apiVersion}}/{ApiName}";

    public static IVersionedEndpointRouteBuilder MapDoctorApiV1(this IVersionedEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup(BaseUrl).HasApiVersion(1);
        
        group.DisableAntiforgery();


        group.MapPost("", HandleCreateDoctorProfileAsync)
              .WithMetadata(new RequireRolesAttribute("HospitalStaff"));
        group.MapGet("/staff", HandleGetAllDoctorsByStaffAsync)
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
        [AsParameters] GetAllDoctorsByStaffFilters filters)
    {
        _ = Guid.TryParse(context.UserId, out var userId);
        var query = new GetAllDoctorsByStaffQuery()
        {
            HospitalStaffId = userId,
            Pagination = offsetPaginationRequest,
            Filters = filters
        };
        var result = await sender.Send(query);
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
}
