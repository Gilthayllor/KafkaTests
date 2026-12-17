using System.Text;
using System.Text.Json;
using Confluent.Kafka;

namespace KafkaTests.OrderApi.Infrastructure.Messaging;

public sealed class KafkaEventPublisher(IProducer<string?, string> producer, ILogger<KafkaEventPublisher> logger)
{
    public async Task<bool> PublishEventAsync(string topic, string @event, string eventType, string? key = null, CancellationToken cancellationToken = default)
    {
        var message = new Message<string?, string>
        {
            Value = @event,
            Key = key,
            Headers = new Headers
            {
                {"event-type", Encoding.UTF8.GetBytes(eventType)}
            }
        };

        try
        {
            var result = await producer.ProduceAsync(topic, message, cancellationToken);

            if (result.Status == PersistenceStatus.Persisted)
            {

                logger.LogInformation("Published {EventType} to {Topic} [P:{Partition} O:{Offset}]", eventType,
                    result.Topic, result.Partition.Value, result.Offset.Value);
                return true;
            }

            logger.LogWarning("Event {EventType} not fully persisted. Status: {Status}", eventType, result.Status);
            return false;
        }
        catch (ProduceException<string?, string> ex)
        {
            logger.LogError(ex, "Failed to publish {EventType} to {Topic}: {Reason}", eventType, topic, ex.Error.Reason);
            return false;
        }

    }
}
