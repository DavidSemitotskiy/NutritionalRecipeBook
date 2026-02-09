namespace RabbitMQ.Producer.Models
{
    public class CreateOrderModel
    {
        public string CustomerName { get; init; }

        public string ProductName { get; init; }

        public ushort Quantity { get; init; }
    }
}