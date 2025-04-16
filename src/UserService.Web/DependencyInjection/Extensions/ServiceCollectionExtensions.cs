namespace UserService.DependencyInjection.Extensions;

public static class ServiceCollectionExtensions 
{
    public static IServiceCollection AddConfigurationAppSetting
     (this IServiceCollection services, IConfiguration configuration)
    {
        services
            .Configure<KafkaSettings>(configuration.GetSection(KafkaSettings.SectionName))
            .Configure<UserSettings>(configuration.GetSection(UserSettings.SectionName))
            .Configure<HospitalSettings>(configuration.GetSection(HospitalSettings.SectionName))
            .Configure<DoctorSettings>(configuration.GetSection(DoctorSettings.SectionName));

        return services;
    }

    private static IServiceCollection AddSwaggerServices(this IServiceCollection services)
    {
        services
            .AddSwaggerGenNewtonsoftSupport()
            .AddFluentValidationRulesToSwagger()
            .AddEndpointsApiExplorer()
            .AddSwagger();

        return services;
    }

    public static void ConfigureWebService(this IHostApplicationBuilder builder)
    {
        builder.Services.AddConfigurationAppSetting(builder.Configuration);

        builder.Services.AddCarter();

        builder.Services.AddScoped<ExceptionHandlingMiddleware>();

        builder.Services.AddSwaggerServices();

        builder.Services.AddAuthentication();
        builder.Services.AddAuthorization();

        builder.Services
            .AddApiVersioning(options => options.ReportApiVersions = true)
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            });
    }
}