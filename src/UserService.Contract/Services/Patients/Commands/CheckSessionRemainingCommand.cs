using UserService.Contract.Services.Patients.Responses;

namespace UserService.Contract.Services.Patients.Commands;

public record CheckSessionRemainingCommand : IQuery<Success<CheckSessionRemainingResponse>>
{
    public Guid UserId { get; init; }
}