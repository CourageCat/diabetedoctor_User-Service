using UserService.Contract.Exceptions.Middlewares;
using UserService.Contract.Settings;

namespace UserService.DependencyInjection.Extensions;

public static class ServiceCollectionExtensions 
{
    public static IServiceCollection AddConfigurationAppSetting
     (this IServiceCollection services, IConfiguration configuration)
    {
        services
            .Configure<KafkaSetting>(configuration.GetSection(KafkaSetting.SectionName))
            .Configure<UserSetting>(configuration.GetSection(UserSetting.SectionName))
            .Configure<HospitalSetting>(configuration.GetSection(HospitalSetting.SectionName));

        return services;
    }

    public static void AddWebService(this IHostApplicationBuilder builder)
    {
        builder.Services.AddConfigurationAppSetting(builder.Configuration);

        builder.Services.AddGrpc();

        builder.Services.AddCarter();

        builder.Services.AddScoped<ExceptionHandlingMiddleware>();

        builder.Services.AddAuthorization();
        builder.Services.AddAuthentication();

        builder.Services
            .AddSwaggerGenNewtonsoftSupport()
            .AddFluentValidationRulesToSwagger()
            .AddEndpointsApiExplorer()
            .AddSwagger();

        builder.Services
            .AddApiVersioning(options => options.ReportApiVersions = true)
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            });
    }
}