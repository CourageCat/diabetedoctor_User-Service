namespace UserService.Infrastructure.DependencyInjection.Extensions;

public static class ServiceCollectionExtensions
{
    public static IHostApplicationBuilder AddKafkaConfiguration(this IHostApplicationBuilder builder)
    {
        builder.AddKafkaSettingEventBus();
        builder.AddKafkaProducer();
        builder.AddKafkaEventPublisher();
        builder.AddKafkaConsumer();

        builder.Services.AddSingleton(typeof(IntegrationEventFactory));

        return builder;
    }

    public static void ConfigureInfrastructureService(this IHostApplicationBuilder builder)
    {
        builder.AddKafkaConfiguration();

        builder.Services
          .AddSingleton<ICurrentTimeService, CurrentTimeService>()
          .AddScoped<IUserContext, UserContext>();
    }
}