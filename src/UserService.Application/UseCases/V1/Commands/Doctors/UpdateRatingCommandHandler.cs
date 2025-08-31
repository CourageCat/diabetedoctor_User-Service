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
        double total = doctorFound.NumberOfRating;
        double newRate = command.Rating;
        double avg = (doctorFound.Rating * total + newRate) / (total + 1);
        double doctorRating = Math.Round(avg * 10.0) / 10.0;
        doctorFound.UpdateRating(doctorRating);
        _doctorProfileRepository.Update(doctorFound);
        return Result.Success(new Success("", ""));
    }
}