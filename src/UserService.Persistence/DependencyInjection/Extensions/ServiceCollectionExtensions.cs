using Microsoft.Extensions.Logging;
using UserService.Domain.Abstractions;

namespace UserService.Persistence.DependencyInjection.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddDatabaseConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<ISaveChangesInterceptor, AuditableEntityInterceptor>();

        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            var connectionString = configuration.GetConnectionString("DatabaseConnectionString");

            options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());
            options.UseNpgsql(connectionString);
        });
    }

    public static void ConfigurePersistenceServices(this IHostApplicationBuilder builder)
    {
        builder.Services.AddDatabaseConfiguration(builder.Configuration);

        builder.Services
            .AddScoped(typeof(IUnitOfWork), typeof(UnitOfWork))
            .AddScoped(typeof(IRepositoryBase<,>), typeof(RepositoryBase<,>));
    }
}
