using Confluent.Kafka;
using KafkaTests.OrderConsumers;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<OrderDispatchService>();
builder.Services.AddHostedService<OrderNotifierService>();

var bootstrapServers = builder.Configuration["Kafka:BootstrapServers"] ??
        throw new InvalidOperationException("Configuration Kafka:BootstrapServers not found");

builder.Services.AddKeyedSingleton("notifier-service", (sp, _) =>
{
    return new ConsumerBuilder<string?, string>(new ConsumerConfig
    {
        BootstrapServers = bootstrapServers,
        EnableAutoCommit = false,
        GroupId = "order-notifier",
        AutoOffsetReset = AutoOffsetReset.Earliest
    })
    .Build();
});

builder.Services.AddKeyedSingleton("dispatch-service", (sp, _) =>
{
    return new ConsumerBuilder<string?, string>(new ConsumerConfig
    {
        BootstrapServers = bootstrapServers,
        EnableAutoCommit = false,
        GroupId = "order-dispatch",
        AutoOffsetReset = AutoOffsetReset.Earliest
    })
    .Build();
});



var host = builder.Build();
host.Run();
