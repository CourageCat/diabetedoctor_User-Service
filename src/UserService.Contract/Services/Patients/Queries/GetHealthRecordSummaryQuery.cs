using UserService.Contract.Services.Patients.Responses;

namespace UserService.Contract.Services.Patients.Queries;

public record GetHealthRecordSummaryQuery
   (Guid UserId, DateTimeOffset? Date) : IQuery<Success<HealthRecordSummaryResponse?>>;
