namespace UserService.Contract.Settings;

public class DoctorSettings
{
    public const string SectionName = "DoctorSettings";
    public string DefaultPassword { get; set; } = default!;
}
