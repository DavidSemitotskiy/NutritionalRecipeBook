namespace RabbitMQ.Shared.Messages
{
    public class OrderCreated
    {
        public DateTime CreatedAt { get; init; }

        public string CustomerName { get; init; }

        public string ProductName { get; init; }

        public ushort Quantity { get; init; }
    }
}