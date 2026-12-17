using KafkaTests.OrderApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KafkaTests.OrderApi.Features.Order.GetOrderOutboxes;

public sealed class GetOrderOutboxesEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("api/orders/{orderId:guid}/outboxes", HandleAsync)
            .WithTags("Orders");
    }

    private static async Task<IResult> HandleAsync(
        Guid orderId,
        AppDbContext context,
        CancellationToken cancellationToken)
    {
        var outboxes = await context.OutboxMessages
            .AsNoTracking()
            .Where(message => message.Payload.Contains(orderId.ToString()))
            .OrderBy(message => message.CreatedAt)
            .Select(message => new GetOrderOutboxesResponse(
                message.Id,
                message.Type,
                message.Payload,
                message.CreatedAt,
                message.ProcessedAt))
            .ToListAsync(cancellationToken);

        return Results.Ok(outboxes);
    }
}
