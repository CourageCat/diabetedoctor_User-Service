namespace UserService.Contract.Services.Doctors.Commands;

public record UpdateRatingCommand : ICommand<Success>
{
    public Guid DoctorId { get; init; }
    public double Rating { get; init; }
    public int NumberOfRating { get; init; }
}