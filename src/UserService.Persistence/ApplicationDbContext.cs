namespace UserService.Persistence;

public sealed class ApplicationDbContext :
    DbContext
{
    public ApplicationDbContext(DbContextOptions options) : base(options)
    { }

    protected override void OnModelCreating(ModelBuilder builder)
        => builder.ApplyConfigurationsFromAssembly(AssemblyReference.Assembly);

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
    }

    public DbSet<Domain.Models.User> Users { get; set; }
    public DbSet<Domain.Models.Patient> Patients { get; set; }
    public DbSet<Domain.Models.MedicalRecord> MedicalRecords { get; set; }
    public DbSet<Domain.Models.Doctor> Doctors { get; set; }
    public DbSet<Domain.Models.Hospital> Hospitals { get; set; }
    public DbSet<Domain.Models.HospitalStaff> HospitalStaffs { get; set; }
}