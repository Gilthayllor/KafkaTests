using System;
using KafkaTests.OrderApi.Infrastructure.Messaging;
using KafkaTests.OrderApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KafkaTests.OrderApi.Infrastructure.Outbox;

public class OutboxPublisherService(KafkaEventPublisher publisher, IServiceScopeFactory scopeFactory, TimeProvider timeProvider, ILogger<OutboxPublisherService> logger) : BackgroundService
{
    public override Task StartAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Starting OutboxPublisherService...");
        return base.StartAsync(cancellationToken);
    }

    public override Task StopAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Stopping OutboxPublisherService...");
        return base.StopAsync(cancellationToken);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                var messages = await context.OutboxMessages
                    .Where(x => x.ProcessedAt == null)
                    .OrderBy(x => x.CreatedAt)
                    .ThenBy(x => x.Id)
                    .Take(20)
                    .ToListAsync(stoppingToken);

                var hasUpdates = false;

                foreach (var message in messages)
                {
                    var success = await publisher.PublishEventAsync(
                        topic: "orders",
                        @event: message.Payload,
                        eventType: message.Type,
                        key: message.Key,
                        cancellationToken: stoppingToken);

                    if (success)
                    {
                        message.Proccess(timeProvider.GetUtcNow());
                        hasUpdates = true;
                    }
                }

                if (hasUpdates)
                {
                    await context.SaveChangesAsync(stoppingToken);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error while processing outbox messages.");
            }

            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }
}
