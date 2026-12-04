
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartRetailSystem.API.Data;
using SmartRetail.API.Models;

namespace SmartRetailSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PaymentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Payments
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Payment>>> GetPayments()
        {
            return await _context.Payments.ToListAsync();
        }

        // GET: api/Payments/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Payment>> GetPayment(int id)
        {
            var payment = await _context.Payments
                .FirstOrDefaultAsync(p => p.PaymentId == id);

            if (payment == null)
                return NotFound("Payment not found.");

            return payment;
        }

        // POST: api/Payments
        [HttpPost]
        public async Task<ActionResult<Payment>> CreatePayment(
            Payment payment)
        {
            if (payment.OrderId <= 0 || payment.Amount <= 0)
                return BadRequest("Invalid order ID or payment amount.");

            // Validate payment method
            var allowedMethods = new[] { "UPI", "Cash", "Card" };

            if (string.IsNullOrWhiteSpace(payment.PaymentMethod) ||
                !allowedMethods.Contains(payment.PaymentMethod,
                    StringComparer.OrdinalIgnoreCase))
            {
                return BadRequest(
                    "Invalid payment method. Use UPI, Cash, or Card.");
            }

            var order = await _context.Orders
                .FindAsync(payment.OrderId);

            if (order == null)
                return BadRequest("Order not found.");

            // Check total payments against order amount
            var existingPayments = await _context.Payments
                .Where(p => p.OrderId == payment.OrderId &&
                            p.PaymentStatus != "Failed")
                .SumAsync(p => (decimal?)p.Amount) ?? 0;

            if (existingPayments + payment.Amount > order.TotalAmount)
            {
                return BadRequest(
                    "Payment amount exceeds the remaining order amount.");
            }

            payment.PaymentId = 0;
            payment.PaymentDate = DateTime.Now;
            payment.PaymentStatus = "Pending";
            payment.Order = null;

            _context.Payments.Add(payment);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetPayment),
                new { id = payment.PaymentId },
                payment);
        }

        // PUT: api/Payments/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePayment(
            int id,
            Payment payment)
        {
            if (id != payment.PaymentId)
                return BadRequest("Payment ID mismatch.");

            if (payment.Amount <= 0)
                return BadRequest(
                    "Payment amount must be greater than zero.");

            // Validate payment method
            var allowedMethods = new[] { "UPI", "Cash", "Card" };

            if (string.IsNullOrWhiteSpace(payment.PaymentMethod) ||
                !allowedMethods.Contains(payment.PaymentMethod,
                    StringComparer.OrdinalIgnoreCase))
            {
                return BadRequest(
                    "Invalid payment method. Use UPI, Cash, or Card.");
            }

            // Validate payment status
            var allowedStatuses = new[]
            {
                "Pending", "Completed", "Failed"
            };

            if (string.IsNullOrWhiteSpace(payment.PaymentStatus) ||
                !allowedStatuses.Contains(payment.PaymentStatus,
                    StringComparer.OrdinalIgnoreCase))
            {
                return BadRequest(
                    "Invalid payment status. Use Pending, Completed, or Failed.");
            }

            var existingPayment = await _context.Payments
                .FindAsync(id);

            if (existingPayment == null)
                return NotFound("Payment not found.");

            if (existingPayment.PaymentStatus == "Completed")
            {
                return BadRequest(
                    "Completed payments cannot be modified directly.");
            }

            var order = await _context.Orders
                .FindAsync(payment.OrderId);

            if (order == null)
                return BadRequest("Order not found.");

            // Exclude current payment when checking the total
            var otherPayments = await _context.Payments
                .Where(p => p.OrderId == payment.OrderId &&
                            p.PaymentId != id &&
                            p.PaymentStatus != "Failed")
                .SumAsync(p => (decimal?)p.Amount) ?? 0;

            if (otherPayments + payment.Amount > order.TotalAmount)
            {
                return BadRequest(
                    "Payment amount exceeds the remaining order amount.");
            }

            existingPayment.OrderId = payment.OrderId;
            existingPayment.Amount = payment.Amount;
            existingPayment.PaymentMethod = payment.PaymentMethod;
            existingPayment.PaymentStatus = payment.PaymentStatus;

            // Calculate completed payments
            var completedAmount = await _context.Payments
                .Where(p => p.OrderId == order.OrderId &&
                            p.PaymentStatus == "Completed")
                .SumAsync(p => (decimal?)p.Amount) ?? 0;

            // Automatically update order status
            if (order.Status != "Cancelled")
            {
                order.Status = completedAmount >= order.TotalAmount
                    ? "Completed"
                    : "Pending";
            }

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Payments/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePayment(int id)
        {
            var payment = await _context.Payments
                .FindAsync(id);

            if (payment == null)
                return NotFound("Payment not found.");

            if (payment.PaymentStatus == "Completed")
            {
                return BadRequest(
                    "Completed payments cannot be deleted. Please create a refund instead.");
            }

            if (payment.PaymentStatus != "Pending")
            {
                return BadRequest(
                    "Only pending payments can be deleted.");
            }

            _context.Payments.Remove(payment);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
