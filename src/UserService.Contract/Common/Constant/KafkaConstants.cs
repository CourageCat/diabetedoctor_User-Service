namespace UserService.Contract.Common.Constant;

public static class KafkaConstants
{
    public const string Source = "user-service";
    public const string UserChangedTopic = "user-changed";
    public const string UserServiceUserConsumerGroup = "user-user-group";
}
