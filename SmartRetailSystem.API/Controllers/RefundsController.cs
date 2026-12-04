
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartRetailSystem.API.Data;
using SmartRetail.API.Models;

namespace SmartRetailSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RefundsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RefundsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Refunds
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Refund>>> GetRefunds()
        {
            return await _context.Refunds
                .ToListAsync();
        }

        // GET: api/Refunds/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Refund>> GetRefund(int id)
        {
            var refund = await _context.Refunds
                .FirstOrDefaultAsync(r => r.RefundId == id);

            if (refund == null)
                return NotFound("Refund not found.");

            return refund;
        }

        // POST: api/Refunds
        [HttpPost]
        public async Task<ActionResult<Refund>> CreateRefund(
            CreateRefundRequest request)
        {
            if (request.PaymentId <= 0 || request.Amount <= 0)
                return BadRequest("Invalid payment ID or refund amount.");

            var payment = await _context.Payments
                .FindAsync(request.PaymentId);

            if (payment == null)
                return NotFound("Payment not found.");

            if (payment.PaymentStatus != "Completed")
                return BadRequest(
                    "Only completed payments can be refunded.");

            // Calculate already reserved refunds
            var existingRefunds = await _context.Refunds
                .Where(r => r.PaymentId == request.PaymentId &&
                    (r.RefundStatus == "Pending" ||
                     r.RefundStatus == "Completed"))
                .SumAsync(r => (decimal?)r.Amount) ?? 0;

            var remainingAmount = payment.Amount - existingRefunds;

            if (request.Amount > remainingAmount)
                return BadRequest(
                    "Refund amount exceeds the remaining refundable amount.");

            var refund = new Refund
            {
                PaymentId = request.PaymentId,
                Amount = request.Amount,
                Reason = request.Reason,
                RefundStatus = "Pending",
                RefundDate = DateTime.Now
            };

            _context.Refunds.Add(refund);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetRefund),
                new { id = refund.RefundId },
                refund);
        }

        // PUT: api/Refunds/5/complete
        [HttpPut("{id}/complete")]
        public async Task<IActionResult> CompleteRefund(int id)
        {
            using var transaction =
                await _context.Database.BeginTransactionAsync();

            var refund = await _context.Refunds
                .FirstOrDefaultAsync(r => r.RefundId == id);

            if (refund == null)
                return NotFound("Refund not found.");

            if (refund.RefundStatus != "Pending")
                return BadRequest(
                    "Only pending refunds can be completed.");

            var payment = await _context.Payments
                .FirstOrDefaultAsync(p => p.PaymentId == refund.PaymentId);

            if (payment == null)
                return NotFound("Payment not found.");

            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.OrderId == payment.OrderId);

            if (order == null)
                return NotFound("Order not found.");

            // Mark refund as completed
            refund.RefundStatus = "Completed";

            // Calculate total completed payments
            var completedPayments = await _context.Payments
                .Where(p => p.OrderId == order.OrderId &&
                            p.PaymentStatus == "Completed")
                .SumAsync(p => (decimal?)p.Amount) ?? 0;

            // Calculate completed refunds, including this refund
            var otherCompletedRefunds = await _context.Refunds
                .Where(r => r.PaymentId != 0 &&
                            r.RefundId != id &&
                            r.RefundStatus == "Completed" &&
                            _context.Payments.Any(p =>
                                p.PaymentId == r.PaymentId &&
                                p.OrderId == order.OrderId))
                .SumAsync(r => (decimal?)r.Amount) ?? 0;

            var totalRefunded = otherCompletedRefunds + refund.Amount;
            var netPaidAmount = completedPayments - totalRefunded;

            // Update order status
            if (order.Status != "Cancelled")
            {
                if (netPaidAmount <= 0 && totalRefunded > 0)
                {
                    order.Status = "Refunded";
                }
                else if (totalRefunded > 0)
                {
                    order.Status = "PartiallyRefunded";
                }
                else if (netPaidAmount >= order.TotalAmount)
                {
                    order.Status = "Completed";
                }
                else
                {
                    order.Status = "Pending";
                }
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return NoContent();
        }
    }

    public class CreateRefundRequest
    {
        public int PaymentId { get; set; }

        public decimal Amount { get; set; }

        public string? Reason { get; set; }
    }
}
