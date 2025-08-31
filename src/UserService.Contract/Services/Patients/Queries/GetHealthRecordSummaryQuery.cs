using UserService.Contract.Services.Patients.Responses;

namespace UserService.Contract.Services.Patients.Queries;

public record GetHealthRecordSummaryQuery
   (Guid UserId, DateTimeOffset? FromDate = null, DateTimeOffset? ToDate = null) : IQuery<Success<List<HealthRecordSummaryResponse>>>;
