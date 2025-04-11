using UserService.Contract.Services.User.Commands;
using UserService.Contract.Services.User.Queries;

namespace UserService.Presentation.Endpoints.V1;

public static class UserEndpoint
{
    public const string ApiName = "users";
    private const string BaseUrl = $"/api/v{{version:apiVersion}}/{ApiName}";

    public static IVersionedEndpointRouteBuilder MapUserApiV1(this IVersionedEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup(BaseUrl).HasApiVersion(1);

        group.MapPost("create-user", HandleCreateUserAsync);
        group.MapGet("me", HandleGetMyInfoAsync);

        return builder;
    }

    private static async Task<IResult> HandleCreateUserAsync(ISender sender,
        [FromBody] CreateUserCommand request)
    {
        var result = await sender.Send(request);
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }

    private static async Task<IResult> HandleGetMyInfoAsync(ISender sender)
    {
        var userId = "898a80c2-b6a6-4e80-acae-442a7cee76c6";
        _ = Guid.TryParse(userId, out var userIdParsed);
        var result = await sender.Send(new GetInfoUserByIdQuery(userIdParsed));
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