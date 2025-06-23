using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using UserService.Contract.Infrastructure;
using UserService.Infrastructure.Services;

namespace UserService.Infrastructure.DependencyInjection.Extensions;

public static class ServiceCollectionExtensions
{
    public static void ConfigureInfrastructureService(this IHostApplicationBuilder builder)
    {
        builder.Services.AddHostedService<QueuedHostedService>();

        builder.Services.AddSingleton<IBackgroundTaskQueue, BackgroundTaskQueue>();
    }
}