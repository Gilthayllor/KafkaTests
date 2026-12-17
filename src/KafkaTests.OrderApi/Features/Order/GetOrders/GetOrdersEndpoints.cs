using System;
using KafkaTests.OrderApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KafkaTests.OrderApi.Features.Order.GetOrders;

public sealed class GetOrdersEndpoints
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("api/orders/create", HandleAsync)
            .WithTags("Orders");
    }

    private static async Task<IResult> HandleAsync(AppDbContext context, CancellationToken cancellationToken)
    {
        var orders = await context.Orders.AsNoTracking().ToListAsync();

        return Results.Ok(orders);
    }
}
