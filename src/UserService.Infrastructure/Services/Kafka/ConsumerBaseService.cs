using KafkaFlow;
using KafkaFlow.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace UserService.Infrastructure.Services.Kafka;

public abstract class ConsumerBaseService
{
    protected virtual string Topic { get; }

    public virtual void ConfigureService(IServiceCollection services)
    {
        services.AddKafka(kafka => 
            kafka.AddCluster(cluster => 
                cluster
                    .WithBrokers(["localhost:9092"])
                    .AddConsumer(consumer => 
                        consumer
                            .Topic(Topic)
                            .WithBufferSize(100)
                            .WithWorkersCount(1)
                            .AddMiddlewares(ConfigureMiddlewares)
                    )
            )
        );
    }

    protected abstract void ConfigureMiddlewares(IConsumerMiddlewareConfigurationBuilder middlewares);

}