namespace UserService.Persistence.Repositories;

public class HospitalRepository(ApplicationDbContext context)
    : RepositoryBase<Domain.Models.Hospital, Guid>(context), IHospitalRepository
{
}