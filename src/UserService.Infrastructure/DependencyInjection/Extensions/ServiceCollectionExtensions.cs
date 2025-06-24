using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using UserService.Contract.Infrastructure;
using UserService.Infrastructure.EventBus;
using UserService.Infrastructure.EventBus.Kafka;
using UserService.Infrastructure.Services;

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

        builder.Services.AddHostedService<QueuedHostedService>();

        builder.Services.AddSingleton<IBackgroundTaskQueue, BackgroundTaskQueue>();
    }
}