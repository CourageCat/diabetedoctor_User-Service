using UserService.Contract.Services.Doctor.Responses;
namespace UserService.Contract.Services.Doctor.Queries;

public record GetDoctorInfoQuery(Guid UserId) : IQuery<Success<GetDoctorInfoResponse>>;

