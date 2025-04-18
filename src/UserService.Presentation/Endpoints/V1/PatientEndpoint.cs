using UserService.Contract.Infrastructure.Services;
using UserService.Contract.Services.Patient.Commands;
using UserService.Contract.Services.Patient.Queries;

namespace UserService.Presentation.Endpoints.V1;

public static class PatientEndpoint
{
    public const string ApiName = "patients";
    private const string BaseUrl = $"/api/v{{version:apiVersion}}/{ApiName}";

    public static IVersionedEndpointRouteBuilder MapPatientApiV1(this IVersionedEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup(BaseUrl).HasApiVersion(1);

        group.MapPut(string.Empty, HandleUpdateMyPatientInfoAsync).DisableAntiforgery().RequireAuthorization();
        group.MapGet("/me", HandleGetMyPatientInfoAsync).RequireAuthorization();

        return builder;
    }

    private static async Task<IResult> HandleUpdateMyPatientInfoAsync(ISender sender, IUserContext userContext, [FromBody] UpdateMyPatientInfoCommand request)
    {
        var userId = userContext.UserId;
        _ = Guid.TryParse(userId, out var userIdParsed);
        var updateMyPatientInfoCommand = request with { UserId = userIdParsed };

        var result = await sender.Send(updateMyPatientInfoCommand);

        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }


    private static async Task<IResult> HandleGetMyPatientInfoAsync(ISender sender, IUserContext userContext)
    {
        var userId = userContext.UserId;
        _ = Guid.TryParse(userId, out var userIdParsed);

        var result = await sender.Send(new GetMyPatientInfoQuery(userIdParsed));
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

