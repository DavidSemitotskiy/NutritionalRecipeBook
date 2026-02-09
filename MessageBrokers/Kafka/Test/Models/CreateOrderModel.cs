namespace Test.Models
{
    public class CreateOrderModel
    {
        public string CustomerName { get; init; }

        public string ProductName { get; init; }

        public ushort Quantity { get; init; }
    }
}