using System.Text.RegularExpressions;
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

        group.MapPost("/patients", HandleCreatePatientProfileAsync);
        group.MapPost("/patients/records/weight", HandleCreateWeightValueAsync);
        group.MapPost("/patients/records/height", HandleCreateHeightValueAsync);
        group.MapPost("/patients/records/blood-pressure", HandleCreateBloodPressureValueAsync);
        group.MapPost("/patients/records/blood-glucose", HandleCreateBloodGlucoseAsync);
        group.MapPost("/patients/records/hbA1c", HandleCreateHbA1cGlucoseAsync);


        group.MapGet("/patients/records", HandleGetHealthRecordsAsync);

        return builder;
    }

    private static async Task<IResult> HandleCreatePatientProfileAsync(
       ISender sender,
       [FromBody] CreatePatientProfileCommand request)
    {
        var result = await sender.Send(request);
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }

    private static async Task<IResult> HandleCreateWeightValueAsync(
       ISender sender,
       [FromBody] CreateWeightValueCommand request)
    {
        var result = await sender.Send(request);
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }

    private static async Task<IResult> HandleCreateHeightValueAsync(
        ISender sender,
        [FromBody] CreateHeightValueCommand request)
    {
        var result = await sender.Send(request);
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }

    private static async Task<IResult> HandleCreateBloodPressureValueAsync(
       ISender sender,
       [FromBody] CreateBloodPressureValueCommand request)
    {
        var result = await sender.Send(request);
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }

    private static async Task<IResult> HandleCreateBloodGlucoseAsync(
       ISender sender,
       [FromBody] CreateBloodGlucoseValueCommand request)
    {
        var result = await sender.Send(request);
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }

    private static async Task<IResult> HandleCreateHbA1cGlucoseAsync(
       ISender sender,
       [FromBody] CreateHbA1cValueCommand request)
    {
        var result = await sender.Send(request);
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }

    private static async Task<IResult> HandleGetHealthRecordsAsync(
        ISender sender,
        [FromQuery] string recordTypes,
        [FromQuery] bool newest = true,
        [FromQuery] string? fromDate = null,
        [FromQuery] string? toDate = null
    )
    {
        var userId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var fromDateParse = ParseDateTimeOffset(fromDate);
        var toDateParse = ParseDateTimeOffset(toDate);

        var parsedRecordTypes = recordTypes
         .Split(',', StringSplitOptions.RemoveEmptyEntries)
         .Select(rt => rt.Trim())
         .Select(rt => Enum.TryParse<RecordEnum>(rt, true, out var result) ? (RecordEnum?)result : null)
         .Where(rt => rt != null)
         .Select(rt => rt.Value)
         .ToList();

        var result = await sender.Send(new GetHealthRecordValuesQuery(userId, parsedRecordTypes, newest, fromDateParse, toDateParse));
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }

    private static DateTimeOffset? ParseDateTimeOffset(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return null;

        var fixedStr = Regex.Replace(input, @"(\s)(\d{2})(\d{2})$", m => $"+{m.Groups[2].Value}:{m.Groups[3].Value}");

        if (DateTimeOffset.TryParse(fixedStr, out var dto))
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
