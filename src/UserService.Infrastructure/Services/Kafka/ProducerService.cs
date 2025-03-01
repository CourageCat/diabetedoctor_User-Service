using Confluent.Kafka;
using KafkaFlow;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using UserService.Contract.Abstractions.Kafka;

namespace UserService.Infrastructure.Services.Kafka;

public class ProducerService : IProducerService
{
    private readonly IMessageProducer<ProducerService> _producer;
    private readonly ILogger<ProducerService> _logger;

    public ProducerService(IMessageProducer<ProducerService> producer, ILogger<ProducerService> logger)
    {
        _producer = producer;
        _logger = logger;
    }

    public async Task<bool> ProduceAsync(string topic, string message)
    {
        try
        {
            // var kafkaMessage = new Message<string, string> { Value = message };
            // var deliveryResult = await _producer.ProduceAsync(topic, kafkaMessage);
            var deliveryResult = await _producer.ProduceAsync(topic, null, message);
            Console.WriteLine($"Produced message to '{deliveryResult.TopicPartitionOffset}'");
            return true;
        }
        catch (ProduceException<string, string> ex)
        {
            _logger.LogError("Failed to deliver message: {ex.Error.Reason}", ex.Error.Reason);
            return false;
        }
    }

    public async Task<bool> ProduceWithKeyAsync(string topic, string key, string message)
    {
        try
        {
            var deliveryResult = await _producer.ProduceAsync(topic, key, message);
            Console.WriteLine($"Produced message to '{deliveryResult.TopicPartitionOffset}' with key: {key}");
            return true;
        }
        catch (ProduceException<string, string> ex)
        {
            _logger.LogError("Failed to deliver message with key: {key}. Error: {ex.Error.Reason}", key, ex.Error.Reason);
            return false;
        }
    }

    public async Task<bool> ProduceObjectAsync<T>(string topic, T obj)
    {
        try
        {
            
            var deliveryResult = await _producer.ProduceAsync(topic, null, obj);
            Console.WriteLine($"Produced message to '{deliveryResult.TopicPartitionOffset}'");
            return true;
        }
        catch (ProduceException<string, string> ex)
        {
            _logger.LogError("Failed to deliver message: {ex.Error.Reason}", ex.Error.Reason);
            return false;
        }
    }

    public async Task<bool> ProduceObjectWithKeyAsync<T>(string topic, string key, T obj)
    {
        try
        {            
            var deliveryResult = await _producer.ProduceAsync(topic, key, obj);
            Console.WriteLine($"Produced message to '{deliveryResult.TopicPartitionOffset}'");
            return true;
        }
        catch (ProduceException<string, string> ex)
        {
            _logger.LogError("Failed to deliver message: {ex.Error.Reason}", ex.Error.Reason);
            return false;
        }
    }

    // public Task ProduceObjectWithKeyAsyncBatch<T>(string topic, string key, T obj)
    // {
    //     try
    //     {
    //         _producer.ProduceAsync(topic, key, obj);
    //     }
    //     catch (ProduceException<string, string> ex)
    //     { 
    //         _logger.LogError("Failed to deliver message: {ex.Error.Reason}", ex.Error.Reason);
    //         return Task.FromException(ex);
    //     }
    //     return Task.CompletedTask;
    // }
}