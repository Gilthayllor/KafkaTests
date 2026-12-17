using System;
using KafkaTests.OrderApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KafkaTests.OrderApi.Features.Order.GetOrder;

public sealed class GetOrderEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("api/orders/{id:guid}", HandleAsync)
            .WithTags("Orders");
    }

    private static async Task<IResult> HandleAsync(string id, AppDbContext context, CancellationToken cancellationToken)
    {
        var order = await context.Orders.AsNoTracking().FirstOrDefaultAsync(x => x.Id.ToString().Equals(id), cancellationToken);

        return order is null ? Results.NotFound() : Results.Ok(GetOrderResponse.FromOrder(order));
    }
}
