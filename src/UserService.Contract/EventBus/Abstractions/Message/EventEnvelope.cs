namespace UserService.Contract.EventBus.Abstractions.Message;

public class EventEnvelope
{
    public string EventTypeName { get; set; } = default!;
    public string Message { get; set; } = default!;
    public string? Source { get; set; }

    public EventEnvelope() { }

    public EventEnvelope(Type type, string eventMessage, string? source = null)
        : this(type.Name!, eventMessage, source) { }

    private EventEnvelope(string eventTypeName, string eventMessage, string? source)
    {
        EventTypeName = eventTypeName ?? throw new ArgumentNullException(nameof(eventTypeName));
        Message = eventMessage ?? throw new ArgumentNullException(nameof(eventMessage));
        Source = source;
    }
}