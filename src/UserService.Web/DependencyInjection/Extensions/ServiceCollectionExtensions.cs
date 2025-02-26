
using Carter;

namespace UserService.DependencyInjection.Extensions;

public static class ServiceCollectionExtensions 
{
    public static IServiceCollection AddWebService(this IServiceCollection services)
    {
        services.AddCarter();

        services.AddAuthorization();
        services.AddAuthentication();
        
        services
            .AddSwaggerGenNewtonsoftSupport()
            .AddFluentValidationRulesToSwagger()
            .AddEndpointsApiExplorer()
            .AddSwagger();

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