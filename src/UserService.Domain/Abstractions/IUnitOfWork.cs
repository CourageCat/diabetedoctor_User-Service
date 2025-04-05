using UserService.Domain.Abstractions.Repositories;

namespace UserService.Domain.Abstractions;

public interface IUnitOfWork : IAsyncDisposable, IDisposable
{
   Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
