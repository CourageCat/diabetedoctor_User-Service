namespace UserService.Api.DependencyInjection.Extensions;

public static class ServiceCollectionExtensions 
{
    public static IServiceCollection AddConfigurationAppSetting
     (this IServiceCollection services, IConfiguration configuration)
    {
        return services;
    }

    private static IServiceCollection AddSwaggerServices(this IServiceCollection services)
    {
        services
            .AddSwaggerGenNewtonsoftSupport()
            .AddEndpointsApiExplorer()
            .AddSwagger();

        return services;
    }

    public static void ConfigureApiService(this IHostApplicationBuilder builder)
    {
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddConfigurationAppSetting(builder.Configuration);

        builder.Services.AddCarter();

        builder.Services
             .AddTransient<ExceptionHandlingMiddleware>()
             .AddTransient<RequireRoleMiddleware>();

        builder.Services.AddSwaggerServices();

        builder.Services.AddHttpClient("AiService", client =>
        {
            client.BaseAddress = new Uri("http://127.0.0.1:8000");
        });

        builder.Services
            .AddApiVersioning(options => options.ReportApiVersions = true)
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            });
    }
}