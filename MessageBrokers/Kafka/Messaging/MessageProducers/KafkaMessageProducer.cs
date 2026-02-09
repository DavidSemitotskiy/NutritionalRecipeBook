using MassTransit;
using Messaging.Interfaces;

namespace Messaging.MessageProducers
{
    public class KafkaMessageProducer<TMessage> : IMessageProducer<TMessage>
         where TMessage : class
    {
        private readonly ITopicProducer<TMessage> _topicProducer;

        public KafkaMessageProducer(ITopicProducer<TMessage> topicProducer)
        {
            _topicProducer = topicProducer;
        }

        public async Task ProduceAsync(TMessage message)
        {
            await _topicProducer.Produce(message);
        }
    }
}