using KafkaFlow;
using KafkaFlow.Serializer;
using Microsoft.Extensions.DependencyInjection;
using UserService.Infrastructure.Services.Kafka;

namespace UserService.Infrastructure.DependencyInjection.Extensions;

public static class KafkaExtensions
{
    public static void AddKafka (this IServiceCollection services)
    {
        services.AddKafka(kafka => kafka
            .AddCluster(cluster => cluster
                .WithBrokers(new[] { "localhost:9092" })
                .AddProducer<ProducerService>(
                    producer => 
                        producer
                            // .DefaultTopic("test")
                            .WithAcks(Acks.All)
                            .AddMiddlewares(middlewares => middlewares
                                .AddSerializer<JsonCoreSerializer>()
                            )
                        )
            )
        );
    }
}