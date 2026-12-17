using System.Text;
using System.Text.Json;
using Confluent.Kafka;

namespace KafkaTests.OrderConsumers;

public class OrderNotifierService([FromKeyedServices("notifier-service")] IConsumer<string?, string> consumer, ILogger<OrderNotifierService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        consumer.Subscribe("orders");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var result = consumer.Consume(stoppingToken);

                var headers = result.Message.Headers;
                if (headers is null || !headers.TryGetLastBytes("event-type", out var eventTypeBytes) || eventTypeBytes is null)
                {
                    logger.LogWarning(
                        "Mensage without 'event-type' header ignored. Topic={Topic}, Partition={Partition}, Offset={Offset}",
                        result.Topic,
                        result.Partition.Value,
                        result.Offset.Value);

                    consumer.Commit(result);
                    continue;
                }

                var eventType = Encoding.UTF8.GetString(eventTypeBytes);

                if ((eventType ?? "").Equals("OrderCreatedEvent", StringComparison.OrdinalIgnoreCase))
                {
                    logger.LogInformation("OrderNotifierService - received message: {message}", result.Message.Value);
                }

                consumer.Commit(result);
            }
            catch (ConsumeException ex) when (ex.Error.Code == ErrorCode.UnknownTopicOrPart)
            {
                logger.LogWarning("Topic not found...");
                await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
            }
        }
    }
}
