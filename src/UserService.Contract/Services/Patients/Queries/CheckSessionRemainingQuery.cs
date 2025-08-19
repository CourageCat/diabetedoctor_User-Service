namespace UserService.Contract.Services.Patients.Queries;

public record CheckSessionRemainingQuery : IQuery<Success>
{
    public Guid UserId { get; init; }
}