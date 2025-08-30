namespace UserService.Domain.Abstractions.Repositories;

public interface IUserPackageRepository : IRepositoryBase<UserPackage, Guid>
{
    Task<UserPackage?> GetFirstPackageAsync(Guid userId, bool isActive, CancellationToken cancellationToken);
}