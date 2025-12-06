namespace Orders.Api.Models
{
    public class Order
    {
        public int Id { get; set; }                 // Id de la orden
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public OrderStatus Status { get; set; } = OrderStatus.Created;

        public List<OrderItem> Items { get; set; } = new();

        public decimal TotalAmount => Items.Sum(i => i.LineTotal);
    }
}
