namespace UserService.Contract.Services.Doctors.Filters;
public static class Filter
{
    public record DoctorFilter
    {
        public string? SearchContent { get; init; }
        public GenderEnum? Gender { get; init; }
        public DoctorPositionEnum? Position { get; init; }
        public Guid? HospitalStaffId { get; init; }
        public Guid? HospitalId { get; init; }
    }
}
