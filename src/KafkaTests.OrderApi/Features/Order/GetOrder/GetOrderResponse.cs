using KafkaTests.OrderApi.Domain;

namespace KafkaTests.OrderApi.Features.Order.GetOrder;

public record GetOrderResponse(Guid Id, int CustomerId, decimal TotalAmount, OrderStatus Status, DateTimeOffset CreatedAt)
{
    public static GetOrderResponse FromOrder(Domain.Order.Order order)
    {
        return new GetOrderResponse(order.Id, order.CustomerId, order.TotalAmount, order.Status, order.CreatedAt);
    }
};
