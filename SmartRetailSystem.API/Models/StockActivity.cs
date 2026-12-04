
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartRetail.API.Models
{
    [Table("StockActivity")]
    public class StockActivity
    {
        [Key]
        public int ActivityId { get; set; }

        public int ProductId { get; set; }

        public int PreviousQuantity { get; set; }

        public int UpdatedQuantity { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
