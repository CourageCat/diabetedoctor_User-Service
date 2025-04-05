namespace UserService.Contract.Settings;

public class UserSettings
{
    public const string SectionName = "UserSettings";
    public string AvatarDefaultUrl { get; set; } = default!;
}