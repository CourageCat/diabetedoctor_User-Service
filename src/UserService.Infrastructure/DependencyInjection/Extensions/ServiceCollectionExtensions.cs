using Microsoft.Extensions.DependencyInjection;
using UserService.Contract.Abstractions.Kafka;
using UserService.Infrastructure.DependencyInjection.Extensions;
using UserService.Infrastructure.Services.Kafka;

namespace UserService.Infrastructure.DependencyInjection.Extentions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastuctureService(this IServiceCollection services)
    {
        services.AddKafka();
        
        services.AddScoped<IProducerService, ProducerService>();
        
        
        return services;
    }
}