namespace Orders.Api.Models
{
    public class OrderItem
    {
        public int ProductId { get; set; }   // Id del producto en Inventarios.Api
        public int Quantity { get; set; }    // Cantidad pedida
        public decimal UnitPrice { get; set; } // Precio unitario al momento de la orden
        public decimal LineTotal => UnitPrice * Quantity;
    }
}
