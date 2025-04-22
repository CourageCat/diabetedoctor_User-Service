using UserService.Contract.Services.Patient.Responses;

namespace UserService.Contract.Services.Patient.Queries;

public record GetPatientInfoQuery(Guid UserId) : IQuery<Success<GetPatientInfoResponse>>;
