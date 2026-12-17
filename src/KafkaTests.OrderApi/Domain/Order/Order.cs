namespace KafkaTests.OrderApi.Domain.Order;

public class Order
{
    public Guid Id { get; init; }
    public int CustomerId { get; init; }
    public decimal TotalAmount { get; init; }
    public OrderStatus Status { get; init; } = OrderStatus.Pending;
    public DateTimeOffset CreatedAt { get; init; }

    private Order(int customerId, decimal totalAmount, DateTimeOffset createdAt)
    {
        Id = Guid.NewGuid();
        CustomerId = customerId;
        TotalAmount = totalAmount;
        CreatedAt = createdAt;
    }

    public static Order Create(int customerId, decimal totalAmount, DateTimeOffset createdAt)
    {
        return new Order(customerId, totalAmount, createdAt);
    }
}
