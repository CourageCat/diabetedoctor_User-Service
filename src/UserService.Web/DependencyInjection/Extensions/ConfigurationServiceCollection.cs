namespace UserService.DependencyInjection.Extensions;

public static class ConfigurationServiceCollection
{
    public static IServiceCollection AddConfigurationAppSetting
     (this IServiceCollection services, IConfiguration configuration)
    {
        services
            .Configure<UserSetting>(configuration.GetSection(UserSetting.SectionName));

        return services;
    }
}
