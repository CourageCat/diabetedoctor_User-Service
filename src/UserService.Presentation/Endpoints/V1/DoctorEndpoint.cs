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
        
        group.MapGet("", HandleGetAllDoctorsAsync)
            .WithMetadata(new RequireRolesAttribute("Patient", "HospitalStaff"));
        group.MapGet("{doctorId}", HandleGetDoctorByIdAsync)
            .WithMetadata(new RequireRolesAttribute("Patient", "HospitalStaff"));
        return builder;
    }
    
    private static async Task<IResult> HandleGetAllDoctorsAsync(ISender sender, IUserContext context, 
        [AsParameters] CursorPaginationRequest cursorPaginationRequest,
        [AsParameters] GetAllDoctorsFilter filters)
    {
        _ = Guid.TryParse(context.UserId, out var userId);
        var query = new GetAllDoctorsQuery
        {
            Pagination = cursorPaginationRequest,
            Filters = filters
        };
        var result = await sender.Send(query);
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
    
    private static async Task<IResult> HandleGetDoctorByIdAsync(ISender sender, IUserContext context, 
        Guid doctorId)
    {
        var query = new GetDoctorByIdQuery
        {
            DoctorId = doctorId
        };
        var result = await sender.Send(query);
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
}
