using Microsoft.Extensions.Hosting;

namespace UserService.Persistence.DependencyInjection.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddDatabaseConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<ISaveChangesInterceptor, AuditableEntityInterceptor>();

        // Regist InitialData
        services.AddSingleton<InitialData>();

        var connectionStrings = configuration.GetConnectionString("Database");

        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());
            options.UseNpgsql(connectionStrings);
        });
    }

    public static void AddPersistenceServices(this IHostApplicationBuilder builder)
    {
        builder.Services.AddDatabaseConfiguration(builder.Configuration);

        builder.Services.AddScoped<IUnitOfWork, UnitOfWork>()
            .AddScoped(typeof(IRepositoryBase<,>), typeof(RepositoryBase<,>))
            .AddScoped<IUserRepository, UserRepository>()
            .AddScoped<IHospitalRepository, HospitalRepository>();

    }
}
