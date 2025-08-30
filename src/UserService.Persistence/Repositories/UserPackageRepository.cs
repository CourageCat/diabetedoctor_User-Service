namespace UserService.Persistence.Repositories;

public class UserPackageRepository(ApplicationDbContext context) : RepositoryBase<UserPackage, Guid>(context), IUserPackageRepository
{
    public async Task<UserPackage?> GetFirstPackageAsync(Guid userId, bool isActive, CancellationToken cancellationToken)
    {
        var status = isActive ? PackageStatusType.Active : PackageStatusType.NotActive;
        return await context.UserPackages
            .Where(up => up.Status == status && up.UserId == userId)
            .OrderBy(up => up.CreatedDate)
            .FirstOrDefaultAsync(cancellationToken);
    }
}