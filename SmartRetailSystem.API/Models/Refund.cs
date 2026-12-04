
using System.ComponentModel.DataAnnotations;

namespace SmartRetail.API.Models
{
    public class Refund
    {
        public int RefundId { get; set; }

        [Required]
        public int PaymentId { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        public string? Reason { get; set; }

        public string RefundStatus { get; set; } = "Pending";

        public DateTime RefundDate { get; set; }

        public Payment? Payment { get; set; }
    }
}
