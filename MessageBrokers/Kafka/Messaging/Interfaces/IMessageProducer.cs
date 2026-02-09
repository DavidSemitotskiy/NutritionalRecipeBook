namespace Messaging.Interfaces
{
    public interface IMessageProducer<TMessage> where TMessage : class
    {
        public Task ProduceAsync(TMessage message);
    }
}