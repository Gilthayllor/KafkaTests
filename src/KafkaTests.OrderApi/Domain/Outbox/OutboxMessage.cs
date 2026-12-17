using System.Runtime.InteropServices;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace KafkaTests.OrderApi.Domain.Outbox;

public class OutboxMessage
{
    public Guid Id { get; private set; }
    public string Type { get; private set; } = string.Empty;
    public string Key { get; private set; } = string.Empty;
    public string Payload { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? ProcessedAt { get; private set; }

    private OutboxMessage()
    {
    }

    public static OutboxMessage Create<T>(string type, string key, T payload, DateTimeOffset createdAt)
    {
        var payloadAsString = JsonSerializer.Serialize(payload);

        return new OutboxMessage
        {
            Id = Guid.NewGuid(),
            Type = type,
            Key = key,
            Payload = payloadAsString,
            CreatedAt = createdAt
        };
    }

    public void Proccess(DateTimeOffset proccessedAt)
    {
        ProcessedAt = proccessedAt;
    }
}
