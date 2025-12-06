namespace Inventarios.Api.Dtos
{
    public class ProductCreateUpdateDto
    {
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class UpdateStockDto
    {
        // Puede ser positivo (sumar) o negativo (restar)
        public int QuantityChange { get; set; }
    }
}
