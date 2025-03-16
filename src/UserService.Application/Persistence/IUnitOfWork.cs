using UserService.Application.Persistence.Repository;

namespace UserService.Application.Persistence;

public interface IUnitOfWork : IAsyncDisposable, IDisposable
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    IUserRepository UserRepository { get; }
    IHospitalRepository HospitalRepository { get; }
}