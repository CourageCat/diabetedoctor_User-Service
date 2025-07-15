using System.Text.RegularExpressions;
using UserService.Contract.Attributes;
using UserService.Contract.Common.Filters;
using UserService.Contract.DTOs;
using UserService.Contract.DTOs.Doctor;
using UserService.Contract.Enums;
using UserService.Contract.Infrastructure;
using UserService.Contract.Services.Doctors.Commands;
using UserService.Contract.Services.Doctors.Queries;
using static UserService.Contract.Services.Doctors.Filters.Filter;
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
        group.MapGet("/staff", HandleGetAllDoctorsByStaffAsync)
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
    
    private static async Task<IResult> HandleGetAllDoctorsByStaffAsync(ISender sender, IUserContext context, [AsParameters] GetAllDoctorsRequestDto request,
        [AsParameters] QueryPageIndex paging)
    {
        var userId = context.UserId;
        var filterParams = new DoctorFilter
        {
            SearchContent = request.SearchContent,
            Gender = request.Gender,
            Position = request.Position,
            HospitalStaffId = userId != null ? Guid.Parse(userId) : Guid.Empty,
            HospitalId = request.HospitalId,
        };
        var query = new GetAllDoctorsByStaffQuery
        {
            PageIndex = paging.PageIndex,
            PageSize = paging.PageSize,
            Filter = filterParams,
            IsSortAsc = paging.IsSortAsc,
            SortType = request.SortType,
        };
        var result = await sender.Send(query);
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
}
