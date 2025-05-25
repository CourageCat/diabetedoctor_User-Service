namespace UserService.Contract.Settings;

public class KafkaSettings
{
    public const string SectionName = "KafkaSettings";
    public string BootstrapServer { get; init; } = default!;
    public string SaslUsername { get; init; } = null!;
    public string SaslPassword { get; init; } = null!;
}