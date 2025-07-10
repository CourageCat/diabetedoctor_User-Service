namespace UserService.Contract.Settings;

public class DefaultAvatarSettings
{
    public const string SectionName = "DefaultAvatarSettings";
    public string AvatarId { get; init; } = null!;
    public string AvatarUrl { get; init; } = null!;
}

