using Messaging.Enums;
using Messaging.Extensions;
using Test.Consumers;
using Test.Messages;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services
    .AddMessaging(MessageBrokerType.RabbitMQ, builder.Configuration)
    .AddProducer<UserCreatedMessage>()
    .AddProducer<OrderCreatedMessage>()
    .AddConsumer<UserCreatedConsumer, UserCreatedMessage>()
    .AddConsumer<OrderCreatedConsumer, OrderCreatedMessage>()
    .Configure();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();