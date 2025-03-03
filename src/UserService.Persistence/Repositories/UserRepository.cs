namespace UserService.Persistence.Repositories;

public class UserRepository(ApplicationDbContext context)
    : RepositoryBase<Domain.Models.User, Guid>(context), IUserRepository
{
}