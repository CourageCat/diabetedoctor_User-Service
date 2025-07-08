namespace UserService.Persistence.Repositories;

public class UserInfoRepository(ApplicationDbContext context) : RepositoryBase<UserInfo, Guid>(context), IUserInfoRepository
{
    
}