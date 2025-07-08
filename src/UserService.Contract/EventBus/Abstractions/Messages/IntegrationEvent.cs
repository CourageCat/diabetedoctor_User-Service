namespace UserService.Contract.EventBus.Abstractions.Messages;

public record IntegrationEvent : INotification
{
    public Guid EventId { get; private set; } = new UuidV7().Value;
    public DateTime CreationDate { get; private set; } = DateTime.UtcNow;
}