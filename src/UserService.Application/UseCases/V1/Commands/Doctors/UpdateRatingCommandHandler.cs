using UserService.Contract.Services.Doctors.Commands;

namespace UserService.Application.UseCases.V1.Commands.Doctors;

public sealed class UpdateRatingCommandHandler : ICommandHandler<UpdateRatingCommand, Success>
{
    private readonly IRepositoryBase<DoctorProfile, Guid>  _doctorProfileRepository;

    public UpdateRatingCommandHandler(IRepositoryBase<DoctorProfile, Guid> doctorProfileRepository)
    {
        _doctorProfileRepository = doctorProfileRepository;
    }
    
    public async Task<Result<Success>> Handle(UpdateRatingCommand command, CancellationToken cancellationToken)
    {
        var doctorFound = await _doctorProfileRepository.FindSingleAsync(doctor => doctor.UserId == command.DoctorId, true, cancellationToken);
        if (doctorFound is null)
        {
            throw new Exception("Doctor not found");
        }
        doctorFound.UpdateRating(command.Rating, command.NumberOfRating);
        _doctorProfileRepository.Update(doctorFound);
        return Result.Success(new Success("", ""));
    }
}