using System.Data.Entity;

namespace UserService.Persistence.Repositories;

public class HealthRecordRepository(ApplicationDbContext context) : RepositoryBase<HealthRecord, Guid>(context), IHealthRecordRepository
{
    
}