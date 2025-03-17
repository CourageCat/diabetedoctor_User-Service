using UserService.Contract.EventBus.Abstractions.Message;
using UserService.Contract.EventBus.Events.TodoIntegrationEvents;

namespace UserService.Application.UseCase.V1.IntegrationEvents.Todo;

public class TodoExampleIntegrationEventHandler : IIntegrationEventHandler<TodoExampleIntegrationEvent>
{
    public async Task Handle(TodoExampleIntegrationEvent notification, CancellationToken cancellationToken)
    {
        Console.WriteLine(notification.Example);
        await Task.CompletedTask.WaitAsync(cancellationToken);
    }
}