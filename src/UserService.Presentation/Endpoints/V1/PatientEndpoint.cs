using System.Text.RegularExpressions;
using UserService.Contract.Attributes;
using UserService.Contract.Enums;
using UserService.Contract.Services.Patients.Commands;
using UserService.Contract.Services.Patients.Queries;

namespace UserService.Presentation.Endpoints.V1;

public static class PatientEndpoint
{
    public const string ApiName = "users";
    private const string BaseUrl = $"/api/v{{version:apiVersion}}/{ApiName}";

    public static IVersionedEndpointRouteBuilder MapPatientApiV1(this IVersionedEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup(BaseUrl).HasApiVersion(1);

        group.MapPost("/patients", HandleCreatePatientProfileAsync)
              .WithMetadata(new RequireRolesAttribute("Patient"));

        group.MapPost("/patients/records/weight", HandleCreateWeightValueAsync)
            .WithMetadata(new RequireRolesAttribute("Patient"));

        group.MapPost("/patients/records/height", HandleCreateHeightValueAsync)
            .WithMetadata(new RequireRolesAttribute("Patient"));

        group.MapPost("/patients/records/blood-pressure", HandleCreateBloodPressureValueAsync)
            .WithMetadata(new RequireRolesAttribute("Patient"));

        group.MapPost("/patients/records/blood-glucose", HandleCreateBloodGlucoseAsync)
            .WithMetadata(new RequireRolesAttribute("Patient"));

        group.MapPost("/patients/records/hbA1c", HandleCreateHbA1cGlucoseAsync)
            .WithMetadata(new RequireRolesAttribute("Patient"));

        group.MapGet("/patients/records", HandleGetHealthRecordsAsync)
            .WithMetadata(new RequireRolesAttribute("Patient"));

        group.MapGet("/patients/careplan", HandleGetCarePlanMeasurementSchedulesAsync)
            .WithMetadata(new RequireRolesAttribute("Patient"));

        return builder;
    }

    private static async Task<IResult> HandleCreatePatientProfileAsync(
       ISender sender,
       HttpContext context,
       [FromBody] CreatePatientProfileCommand request)
    {
        // Sửa lại
        var userId = Guid.Parse(context.Request.Headers["X-User-Id"]);
        var command = request with { UserId = userId };

        var result = await sender.Send(command);
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }

    private static async Task<IResult> HandleCreateWeightValueAsync(
       ISender sender,
       HttpContext context,
       [FromBody] CreateWeightValueCommand request)
    {
        // Sửa lại
        var userId = Guid.Parse(context.Request.Headers["X-User-Id"]);
        var command = request with { UserId = userId };

        var result = await sender.Send(command);
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }

    private static async Task<IResult> HandleCreateHeightValueAsync(
        ISender sender,
        HttpContext context,
        [FromBody] CreateHeightValueCommand request)
    {
        // Sửa lại
        var userId = Guid.Parse(context.Request.Headers["X-User-Id"]);
        var command = request with { UserId = userId };

        var result = await sender.Send(command);
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }

    private static async Task<IResult> HandleCreateBloodPressureValueAsync(
       ISender sender,
       HttpContext context,
       [FromBody] CreateBloodPressureValueCommand request)
    {
        // Sửa lại
        var userId = Guid.Parse(context.Request.Headers["X-User-Id"]);
        var command = request with { UserId = userId };

        var result = await sender.Send(command);
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }

    private static async Task<IResult> HandleCreateBloodGlucoseAsync(
       ISender sender,
       HttpContext context,
       [FromBody] CreateBloodGlucoseValueCommand request)
    {
        // Sửa lại
        var userId = Guid.Parse(context.Request.Headers["X-User-Id"]);
        var command = request with { UserId = userId };

        var result = await sender.Send(command);
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }

    private static async Task<IResult> HandleCreateHbA1cGlucoseAsync(
       ISender sender,
       HttpContext context,
       [FromBody] CreateHbA1cValueCommand request)
    {
        // Sửa lại
        var userId = Guid.Parse(context.Request.Headers["X-User-Id"]);
        var command = request with { UserId = userId };

        var result = await sender.Send(command);
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }

    private static async Task<IResult> HandleGetHealthRecordsAsync(
        ISender sender,
        HttpContext context,
        [FromQuery] string recordTypes,
        [FromQuery] bool newest = true,
        [FromQuery] string? fromDate = null,
        [FromQuery] string? toDate = null,
        [FromQuery] bool onePerType = true
    )
    {
        // Sửa lại
        var userId = Guid.Parse(context.Request.Headers["X-User-Id"]);

        var fromDateParse = ParseDateTimeOffset(fromDate);
        var toDateParse = ParseDateTimeOffset(toDate);

        var parsedRecordTypes = recordTypes
         .Split(',', StringSplitOptions.RemoveEmptyEntries)
         .Select(rt => rt.Trim())
         .Select(rt => Enum.TryParse<RecordEnum>(rt, true, out var result) ? (RecordEnum?)result : null)
         .Where(rt => rt != null)
         .Select(rt => rt.Value)
         .ToList();

        var result = await sender.Send(new GetHealthRecordValuesQuery(userId, parsedRecordTypes, newest, fromDateParse, toDateParse, onePerType));
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }

    private static async Task<IResult> HandleGetCarePlanMeasurementSchedulesAsync
        (ISender sender, HttpContext context, [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null)
    {
        // Sửa lại
        var userId = Guid.Parse(context.Request.Headers["X-User-Id"]);

        var result = await sender.Send(new GetCarePlanMeasurementQuery(userId, fromDate, toDate));
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }


    private static DateTimeOffset? ParseDateTimeOffset(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return null;

        var normalized = input.Replace('T', ' ');
        normalized = Regex.Replace(normalized, @"([+-]\d{2})(\d{2})$", "$1:$2");
        if (DateTimeOffset.TryParse(normalized, out var dto))
            return dto;

        return null;
    }

    private static IResult HandlerFailure(Result result) =>
        result switch
        {
            { IsSuccess: true } => throw new InvalidOperationException(),
            IValidationResult validationResult =>
                Results.BadRequest(CreateProblemDetails(
                    "Validation Error", StatusCodes.Status400BadRequest,
                    result.Error,
                    validationResult.Errors)),
            _ =>
                Results.BadRequest(CreateProblemDetails(
                    "Bad Request", StatusCodes.Status400BadRequest,
                    result.Error))
        };

    private static ProblemDetails CreateProblemDetails(
        string title,
        int status,
        Error error,
        Error[]? errors = null) =>
        new()
        {
            Title = title,
            Type = error.Code,
            Detail = error.Message,
            Status = status,
            Extensions = { { nameof(errors), errors } }
        };
}
