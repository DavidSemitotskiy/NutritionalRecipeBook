using MassTransit;
using Test.Messages;

namespace Test.Consumers
{
    public class OrderCreatedConsumer : IConsumer<OrderCreatedMessage>
    {
        private readonly ILogger<OrderCreatedConsumer> _logger;

        public OrderCreatedConsumer(ILogger<OrderCreatedConsumer> logger)
        {
            _logger = logger;
        }

        public Task Consume(ConsumeContext<OrderCreatedMessage> context)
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