namespace KafkaTests.Contracts.Events;

public record class OrderCreatedEvent(
    Guid Id,
    int CustomerId,
    decimal TotalAmount,
    DateTimeOffset CreatedAt);
