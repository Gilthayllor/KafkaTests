namespace KafkaTests.OrderApi.Features.Order.GetOrderOutboxes;

public sealed record GetOrderOutboxesResponse(
    Guid Id,
    string Type,
    string Payload,
    DateTimeOffset CreatedAt,
    DateTimeOffset? ProcessedAt);
