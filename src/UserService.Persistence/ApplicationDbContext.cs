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
    
    public override async Task<int> SavedChangesAsync(CancellationToken cancellationToken = default)
    {
        await DispatchDomainEvents(eventData.Context);
        return await base.SavedChangesAsync(eventData, result, cancellationToken);
    }

    // public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
    // {
    //     _ = DispatchDomainEvents(eventData.Context);
    //     return base.SavedChanges(eventData, result);
    // }
    public DbSet<UserInfo> UserInfos { get; set; }
    public DbSet<PatientProfile> PatientProfiles { get; set; }
    public DbSet<HealthRecord> HealthRecords { get; set; }
    public DbSet<CarePlanMeasurementTemplate> CarePlanMeasurements { get; set; }
    public DbSet<CarePlanMeasurementInstance> CarePlanMeasurementInstances { get; set; }
    public DbSet<Media> Medias { get; set; }
    public DbSet<DoctorProfile> DoctorProfiles { get; set; }
    public DbSet<HospitalProfile> HospitalProfiles { get; set; }
    public DbSet<HospitalStaff> HospitalStaffs { get; set; }

    public DbSet<OutboxEvent> OutboxEvents { get; set; }
    public DbSet<OutboxEventConsumer> OutboxEventConsumers { get; set; }
    

}