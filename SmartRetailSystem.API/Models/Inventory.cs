
using System.ComponentModel.DataAnnotations;

namespace SmartRetail.API.Models
{
    public class Inventory
    {
        [Key]
        public int InventoryId { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; }

        public int ReorderLevel { get; set; }

        public DateTime LastUpdated { get; set; }
            = DateTime.UtcNow;
    }
}
