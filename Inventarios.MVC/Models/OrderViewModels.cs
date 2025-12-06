namespace Inventarios.MVC.Models
{
    public class OrderItemViewModel
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public decimal LineTotal => UnitPrice * Quantity;
    }

    public class OrderViewModel
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }

        // Cambiamos de string a int para que coincida con el JSON del API
        public int Status { get; set; }

        public List<OrderItemViewModel> Items { get; set; } = new();

        public decimal TotalAmount => Items.Sum(i => i.LineTotal);

        // Propiedad de solo lectura para mostrar en la vista
        public string StatusText
        {
            get
            {
                return Status switch
                {
                    0 => "Creada",
                    1 => "Cancelada",
                    _ => Status.ToString()
                };
            }
        }
    }

    // Para crear una orden sencilla (1 producto)
    public class OrderCreateViewModel
    {
        public int SelectedProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public List<ProductViewModel> AvailableProducts { get; set; } = new();
    }
}
