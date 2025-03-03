namespace UserService.DependencyInjection.Extensions;

public static class ServiceCollectionExtensions 
{
    public static IServiceCollection AddWebService(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddCarter();

        services.AddAuthorization();
        services.AddAuthentication();
        
        services
            .AddSwaggerGenNewtonsoftSupport()
            .AddFluentValidationRulesToSwagger()
            .AddEndpointsApiExplorer()
            .AddSwagger();

        services.AddConfigureMediatR();
        services.AddConfigurationAppSetting(configuration);

        services.AddDatabaseConfiguration(configuration);
        services.AddInfrastuctureService();
        services.AddPersistenceServices();

        services
            .AddApiVersioning(options => options.ReportApiVersions = true)
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            });
        
        return services;
    }
}