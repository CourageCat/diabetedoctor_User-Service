namespace UserService.Contract.SettingOptions;

public class KafkaSetting
{
    public string BootstrapServer { get; init; } = default!;
    // public string SchemaRegistry { get; init; } = default!;
}