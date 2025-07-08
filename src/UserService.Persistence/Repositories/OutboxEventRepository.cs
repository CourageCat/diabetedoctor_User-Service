namespace UserService.Persistence.Repositories;

public class OutboxEventRepository(ApplicationDbContext context) : RepositoryBase<OutboxEvent, Guid>(context), IOutboxEventRepository
{
    public void SaveAsync(OutboxEvent outboxEvent)
    {
        context.Add(outboxEvent);
    }
}