using System;
using Confluent.Kafka;
using KafkaTests.Contracts.Events;
using KafkaTests.OrderApi.Domain.Outbox;
using KafkaTests.OrderApi.Infrastructure.Messaging;
using KafkaTests.OrderApi.Infrastructure.Persistence;
using Microsoft.Extensions.Options;

namespace KafkaTests.OrderApi.Features.Order.CreateOrder;

public sealed class CreateOrderEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("api/orders/create", HandleAsync)
            .WithTags("Orders");
    }

    private static async Task<IResult> HandleAsync(CreateOrderRequest request, AppDbContext context, TimeProvider timeProvider, CancellationToken cancellationToken)
    {
        var createdAt = timeProvider.GetUtcNow();

        var order = Domain.Order.Order.Create(request.CustomerId, request.TotalAmount, createdAt);

        var @event = new OrderCreatedEvent(
            order.Id,
            order.CustomerId,
            order.TotalAmount,
            order.CreatedAt);

        var outboxMessage = OutboxMessage.Create(nameof(OrderCreatedEvent), order.Id.ToString(), @event, order.CreatedAt);

        context.Orders.Add(order);
        context.OutboxMessages.Add(outboxMessage);

        await context.SaveChangesAsync(cancellationToken);

        return Results.Created($"api/orders/{order.Id}", new { id = order.Id });
    }
}
