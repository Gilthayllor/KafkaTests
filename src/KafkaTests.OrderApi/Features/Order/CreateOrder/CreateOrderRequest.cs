namespace KafkaTests.OrderApi.Features.Order.CreateOrder;

public sealed record CreateOrderRequest(
    int CustomerId,
    decimal TotalAmount);
