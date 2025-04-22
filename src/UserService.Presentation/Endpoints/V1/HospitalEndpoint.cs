using UserService.Contract.Services.Hospital.Commands;

namespace UserService.Presentation.Endpoints.V1;

public static class HospitalEndpoint
{
    public const string ApiName = "hospitals";
    private const string BaseUrl = $"/api/v{{version:apiVersion}}/{ApiName}";

    public static IVersionedEndpointRouteBuilder MapHospitalApiV1(this IVersionedEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup(BaseUrl).HasApiVersion(1);

        group.MapPost(string.Empty, HandleCreateHospitalAsync).DisableAntiforgery();
        group.MapPost("{id}/staff", HandleCreateHospitalStaffAsync);

        return builder;
    }

    private static async Task<IResult> HandleCreateHospitalAsync(ISender sender,
        [FromForm] CreateHospitalCommand request)
    {
        var result = await sender.Send(request);
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }

    private static async Task<IResult> HandleCreateHospitalStaffAsync(ISender sender, string id,
     [FromBody] CreateHospitalStaffCommand request)
    {
        _ = Guid.TryParse(id, out var hospitalIdParsed);
        var createHospitalStaffCommand = request with { HospitalId = hospitalIdParsed };

        var result = await sender.Send(createHospitalStaffCommand);
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }

    private static IResult HandlerFailure(Result result) =>
        result switch
        {
            { IsSuccess: true } => throw new InvalidOperationException(),
            IValidationResult validationResult =>
                Results.BadRequest(
                    CreateProblemDetails(
                        "Validation Error", StatusCodes.Status400BadRequest,
                        result.Error,
                        validationResult.Errors)),
            _ =>
                Results.BadRequest(
                    CreateProblemDetails(
                        "Bab Request", StatusCodes.Status400BadRequest,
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
