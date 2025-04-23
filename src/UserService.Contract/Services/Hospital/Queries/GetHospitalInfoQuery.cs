using UserService.Contract.Services.Hospital.Responses;

namespace UserService.Contract.Services.Hospital.Queries;

public record GetHospitalInfoQuery(Guid UserId) : IQuery<Success<GetHospitalInfoResponse>>;
