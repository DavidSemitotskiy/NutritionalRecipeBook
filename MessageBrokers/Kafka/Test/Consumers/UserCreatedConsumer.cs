using MassTransit;
using Test.Messages;

namespace Test.Consumers
{
    public class UserCreatedConsumer : IConsumer<UserCreatedMessage>
    {
        private readonly ILogger<UserCreatedConsumer> _logger;

        public UserCreatedConsumer(ILogger<UserCreatedConsumer> logger)
        {
            _logger = logger;
        }

        public Task Consume(ConsumeContext<UserCreatedMessage> context)
        {
            var orderCreatedMessage = context.Message;

            _logger.LogInformation(
                "Message consumed: FirstName - {0}, LastName - {1}",
                orderCreatedMessage.FirstName,
                orderCreatedMessage.LastName);

            return Task.CompletedTask;
        }
    }
}