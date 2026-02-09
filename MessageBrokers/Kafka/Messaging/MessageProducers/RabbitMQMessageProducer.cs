using MassTransit;
using Messaging.Interfaces;

namespace Messaging.MessageProducers
{
    public class RabbitMQMessageProducer<TMessage> : IMessageProducer<TMessage>
         where TMessage : class
    {
        private readonly IPublishEndpoint _publishEndpoint;

        public RabbitMQMessageProducer(IPublishEndpoint publishEndpoint)
        {
            _publishEndpoint = publishEndpoint;
        }

        public async Task ProduceAsync(TMessage message)
        {
            await _publishEndpoint.Publish(message);
        }
    }
}