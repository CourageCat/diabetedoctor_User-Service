using Microsoft.Extensions.DependencyInjection;
using UserService.Contract.Abstractions.Kafka;
using UserService.Infrastructure.Services;
using UserService.Infrastructure.Services.Kafka;

namespace UserService.Infrastructure.DependencyInjection.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastuctureService(this IServiceCollection services)
    {
        services.AddKafka();

        services
            .AddSingleton<ICurrentTimeService, CurrentTimeService>()
            .AddScoped<IProducerService, ProducerService>();

        return services;
    }
}