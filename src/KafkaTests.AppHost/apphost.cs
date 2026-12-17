#:package Aspire.Hosting.AppHost@17.0.1
#:package Aspire.Hosting.Dotnet@17.0.1
#:package Aspire.Hosting.Kafka@*

var kafkaAppSettings = "Kafka__BootstrapServers";

var builder = DistributedApplication.CreateBuilder(args);

var kafka = builder.AddKafka("kafka")
    .WithKafkaUI();

var orderApi = builder.AddDotnetProject("OrderApi", "../KafkaTests.OrderApi/KafkaTests.OrderApi.csproj")
    .WithEnvironment(kafkaAppSettings, kafka.Resource.ConnectionStringExpression)
    .WaitFor(kafka);

builder.AddDotnetProject("OrderConsumers", "../KafkaTests.OrderConsumers/KafkaTests.OrderConsumers.csproj")
    .WithEnvironment(kafkaAppSettings, kafka.Resource.ConnectionStringExpression)
    .WaitFor(orderApi);

builder.Build().Run();
