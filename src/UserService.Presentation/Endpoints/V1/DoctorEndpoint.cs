using UserService.Contract.Services.Doctor.Commands;
using UserService.Contract.Services.Doctor.Queries;

namespace UserService.Presentation.Endpoints.V1;

public static class DoctorEndpoint
{
    public const string ApiName = "doctors";
    private const string BaseUrl = $"/api/v{{version:apiVersion}}/{ApiName}";

    public static IVersionedEndpointRouteBuilder MapDoctorApiV1(this IVersionedEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup(BaseUrl).HasApiVersion(1);

        group.MapPost(string.Empty, HandleCreateDoctorAsync).DisableAntiforgery();
        group.MapGet("/me", HandleGetMyDoctorInfoAsync).RequireAuthorization();

        return builder;
    }

    private static async Task<IResult> HandleCreateDoctorAsync(ISender sender,
        [FromForm] CreateDoctorCommand request)
    {
        var result = await sender.Send(request);

        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }
    private static async Task<IResult> HandleGetMyDoctorInfoAsync(ISender sender,
        IUserContext userContext)
    {
        var userId = userContext.UserId;
        _ = Guid.TryParse(userId, out var userIdParsed);

        var result = await sender.Send(new GetDoctorInfoQuery(userIdParsed));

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
