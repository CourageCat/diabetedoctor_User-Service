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
    public DbSet<Domain.Models.UserInfo> UserInfos { get; set; }
    public DbSet<Domain.Models.PatientProfile> PatientProfiles { get; set; }
    public DbSet<Domain.Models.HealthRecord> HealthRecords { get; set; }
    public DbSet<Domain.Models.CarePlanMeasurementTemplate> CarePlanMeasurements { get; set; }
    public DbSet<Domain.Models.CarePlanMeasurementInstance> CarePlanMeasurementInstances { get; set; }
    public DbSet<Domain.Models.Media> Medias { get; set; }
    public DbSet<Domain.Models.DoctorProfile> DoctorProfiles { get; set; }
    public DbSet<Domain.Models.HospitalProfile> HospitalProfiles { get; set; }
    public DbSet<Domain.Models.HospitalStaff> HospitalStaffs { get; set; }

    public DbSet<Domain.Models.OutboxEvent> OutboxEvents { get; set; }
    public DbSet<Domain.Models.OutboxEventConsumer> OutboxEventConsumers { get; set; }
    

}