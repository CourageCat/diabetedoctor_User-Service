using UserService.Contract.Services.Patient.Responses;

namespace UserService.Contract.Services.Patient.Queries;

public record GetMyPatientInfoQuery(Guid UserId) : IQuery<Success<GetPatientInfoResponse>>;
