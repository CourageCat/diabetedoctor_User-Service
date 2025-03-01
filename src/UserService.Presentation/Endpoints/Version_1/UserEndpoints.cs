using Asp.Versioning.Builder;
using KafkaFlow;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserService.Contract.Abstractions.Kafka;
using UserService.Contract.Abstractions.Shared;

namespace UserService.Presentation.Endpoints.Version_1;

public static class UserEndpoints
{
    private const string BaseUrl = "/api/v{version:apiVersion}/users";

    public static IVersionedEndpointRouteBuilder MapUserApiV1(this IVersionedEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup(BaseUrl).HasApiVersion(1);

        group.MapGet(string.Empty, () => "Cho vy");
        group.MapGet("test", Test).WithName("sdfhvbsdcvsdjgvsfvbsdkh");

        // group.MapGet("get-user", HandleGetUserByEmailAsync);

        return builder;
    }

    private static async Task Test(IProducerService producer)
    {
        await Task.WhenAll(
            producer.ProduceAsync("cho_vy", "vy la th cho"),
            producer.ProduceWithKeyAsync("cho_vy_1", new Guid().ToString(), "vy la th cho"),
             producer.ProduceObjectAsync("cho_vy_2", new {name = "vy la th cho", age = 42}),
             producer.ProduceObjectWithKeyAsync("cho_vy_2", new Guid().ToString() , new []
             {
                 new {name = "vy la th cho", age = 42},
                 new {name = "vy la th cho", age = 42},
                 new {name = "vy la th cho", age = 42},

             }) 
        );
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