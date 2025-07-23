using UserService.Contract.Attributes;
using UserService.Contract.Common.Pagination;
using UserService.Contract.Infrastructure;
using UserService.Contract.Services.Doctors.Filters;
using UserService.Contract.Services.Doctors.Queries;
using UserService.Contract.Services.Hospitals.Filteres;
using UserService.Contract.Services.Hospitals.Queries;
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
        
        group.MapGet("", HandleGetAllHospitalsAsync)
            .WithMetadata(new RequireRolesAttribute("SystemAdmin", "Patient"));
        group.MapGet("{hospitalId}", HandleGetHospitalByIdAsync)
            .WithMetadata(new RequireRolesAttribute("SystemAdmin", "Patient"));
        return builder;
    }
    
    private static async Task<IResult> HandleGetAllHospitalsAsync(ISender sender, IUserContext context, 
        [AsParameters] CursorPaginationRequest cursorPaginationRequest,
        [AsParameters] GetAllHospitalsFilter filters)
    {
        //_ = Guid.TryParse(context.UserId, out var userId);
        var query = new GetAllHospitalsQuery()
        {
            Pagination = cursorPaginationRequest,
            Filters = filters
        };
        var result = await sender.Send(query);
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
    
    private static async Task<IResult> HandleGetHospitalByIdAsync(ISender sender, IUserContext context, 
        Guid hospitalId)
    {
        var query = new GetHospitalByIdQuery
        {
            HospitalId = hospitalId
        };
        var result = await sender.Send(query);
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
}