
using System.ComponentModel.DataAnnotations;

namespace SmartRetail.API.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required]
        public string ProductName { get; set; } = string.Empty;

        public int CategoryId { get; set; }

        public int SupplierId { get; set; }

        public decimal Price { get; set; }

        public string? Barcode { get; set; }

        public string? Description { get; set; }
    }
}
