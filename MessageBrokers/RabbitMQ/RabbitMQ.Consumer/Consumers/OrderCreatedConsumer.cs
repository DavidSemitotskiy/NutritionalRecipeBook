using MassTransit;
using RabbitMQ.Shared.Messages;

namespace RabbitMQ.Consumer.Consumers
{
    public class OrderCreatedConsumer : IConsumer<OrderCreated>
    {
        private readonly ILogger<OrderCreatedConsumer> _logger;

        public OrderCreatedConsumer(ILogger<OrderCreatedConsumer> logger)
        {
            _logger = logger;
        }

        public Task Consume(ConsumeContext<OrderCreated> context)
        {
            var orderCreatedMessage = context.Message;

            _logger.LogInformation(
                "Message consumed: CreateadAt - {0}, CustomerName - {1}, ProductName - {2}, Quantity - {3}",
                orderCreatedMessage.CreatedAt,
                orderCreatedMessage.CustomerName,
                orderCreatedMessage.ProductName,
                orderCreatedMessage.Quantity);

            return Task.CompletedTask;
        }
    }
}