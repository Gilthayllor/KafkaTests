using Confluent.Kafka;
using KafkaTests.OrderApi.Common.Extensions;
using KafkaTests.OrderApi.Infrastructure.Messaging;
using KafkaTests.OrderApi.Infrastructure.Outbox;
using KafkaTests.OrderApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(o => o.UseInMemoryDatabase("Orders"));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton(sp =>
{
    var bootstrapServer = builder.Configuration["Kafka:BootstrapServers"] ?? throw new InvalidOperationException();

    return new ProducerBuilder<string?, string>(new ProducerConfig
    {
        BootstrapServers = bootstrapServer
    })
    .Build();
});
builder.Services.AddSingleton<KafkaEventPublisher>();

builder.Services.AddHostedService<OutboxPublisherService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(static o => o.Layout = ScalarLayout.Classic);
}

app.MapEndpoints();

app.Run();
