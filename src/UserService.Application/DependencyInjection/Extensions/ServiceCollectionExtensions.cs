namespace UserService.Application.DependencyInjection.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddConfigureMediatR(this IServiceCollection services)
    => services.AddMediatR(config => config.RegisterServicesFromAssemblies(
                Assembly.GetExecutingAssembly(),
                Assembly.Load("UserService.Infrastructure")
            ))
          .AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationPipelineBehavior<,>))
          .AddTransient(typeof(IPipelineBehavior<,>), typeof(TransactionBehavior<,>))
          .AddValidatorsFromAssembly(Contract.AssemblyReference.Assembly, includeInternalTypes: true);

    public static IServiceCollection AddMappingConfig(this IServiceCollection services)
    {
        TypeAdapterConfig.GlobalSettings.Scan(Assembly.GetExecutingAssembly());
        return services;
    }

    public static void ConfigureApplicationService(this IHostApplicationBuilder builder)
    {
        builder.Services.AddMappingConfig();
        builder.Services.AddConfigureMediatR();
    }
}