namespace Test.Messages
{
    public class OrderCreatedMessage
    {
        public DateTime CreatedAt { get; init; }

        public string CustomerName { get; init; }

        public string ProductName { get; init; }

        public ushort Quantity { get; init; }
    }
}