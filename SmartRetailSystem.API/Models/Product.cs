
namespace SmartRetail.API.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = "";

        public int CategoryId { get; set; }

        public int SupplierId { get; set; }

        public decimal Price { get; set; }

        public string? Barcode { get; set; }

        public string? Description { get; set; }
    }
}
