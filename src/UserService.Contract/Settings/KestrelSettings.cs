namespace UserService.Contract.Settings;

public class KestrelSettings
{
    public const string SectionName = "KestrelSettings";
    public int HttpPortApi { get; init; }
    public int HttpPortGrpc { get; init; }
}