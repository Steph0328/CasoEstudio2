namespace Inventarios.Api.Models
{
    public class Product
    {
        public int Id { get; set; }              // Identificador
        public string Name { get; set; } = "";   // Nombre
        public string Description { get; set; } = ""; // Descripción
        public decimal Price { get; set; }       // Precio
        public int Stock { get; set; }           // Cantidad en inventario
        public bool IsActive { get; set; } = true; // Disponible o no
    }
}
