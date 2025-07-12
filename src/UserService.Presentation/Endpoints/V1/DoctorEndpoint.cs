using System.Text.RegularExpressions;
using UserService.Contract.Attributes;
using UserService.Contract.DTOs;
using UserService.Contract.Enums;
using UserService.Contract.Infrastructure;
using UserService.Contract.Services.Doctors.Commands;
using UserService.Contract.Services.Patients.Commands;
using UserService.Contract.Services.Patients.Queries;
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
        
        return builder;
    }

    private static async Task<IResult> HandleCreateDoctorProfileAsync(
       ISender sender,
       IUserContext context,
       [FromBody] CreateDoctorCommand request)
    {
        // Sửa lại
        var userId = context.UserId;
        var command = request with { HospitalStaffId = userId is not null ? Guid.Parse(userId) : Guid.Empty };

        var result = await sender.Send(command);
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
}
