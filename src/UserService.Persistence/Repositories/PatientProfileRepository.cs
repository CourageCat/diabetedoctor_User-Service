namespace UserService.Persistence.Repositories;

public class PatientProfileRepository(ApplicationDbContext context) : RepositoryBase<PatientProfile, Guid>(context), IPatientProfileRepository
{
    
}