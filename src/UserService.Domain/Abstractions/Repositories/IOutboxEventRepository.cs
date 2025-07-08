namespace UserService.Domain.Abstractions.Repositories;

public interface IOutboxEventRepository : IRepositoryBase<OutboxEvent, Guid>
{
    void SaveAsync(OutboxEvent outboxEvent);
}