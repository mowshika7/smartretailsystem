
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartRetailSystem.API.Data;
using SmartRetail.API.Models;

namespace SmartRetailSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Orders
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
        {
            return await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Items)
                .ToListAsync();
        }

        // GET: api/Orders/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetOrder(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
                return NotFound("Order not found.");

            return order;
        }

        // POST: api/Orders
        [HttpPost]
        public async Task<ActionResult<Order>> CreateOrder(
            CreateOrderRequest request)
        {
            if (request.Items == null || !request.Items.Any())
                return BadRequest(
                    "Order must contain at least one product.");

            if (request.CustomerId <= 0 ||
                request.Items.Any(i => i.ProductId <= 0 || i.Quantity <= 0))
                return BadRequest(
                    "Invalid customer ID, product ID or quantity.");

            using var transaction =
                await _context.Database.BeginTransactionAsync();

            var customer = await _context.Customers
                .FindAsync(request.CustomerId);

            if (customer == null)
                return BadRequest("Customer not found.");

            var requestedItems = request.Items
                .GroupBy(i => i.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    Quantity = g.Sum(i => i.Quantity)
                })
                .ToList();

            var productIds = requestedItems
                .Select(i => i.ProductId)
                .ToList();

            var products = await _context.Products
                .Where(p => productIds.Contains(p.ProductId))
                .ToListAsync();

            var inventories = await _context.Inventory
                .Where(i => productIds.Contains(i.ProductId))
                .ToListAsync();

            var order = new Order
            {
                CustomerId = request.CustomerId,
                OrderDate = DateTime.Now,
                Status = "Pending"
            };

            foreach (var item in requestedItems)
            {
                var product = products.FirstOrDefault(
                    p => p.ProductId == item.ProductId);

                if (product == null)
                    return BadRequest(
                        $"Product {item.ProductId} not found.");

                var inventory = inventories.FirstOrDefault(
                    i => i.ProductId == item.ProductId);

                if (inventory == null)
                    return BadRequest(
                        $"Inventory not found for {product.ProductName}.");

                if (inventory.Quantity < item.Quantity)
                    return BadRequest(
                        $"Insufficient stock for {product.ProductName}. Available: {inventory.Quantity}");

                decimal subtotal = product.Price * item.Quantity;

                order.Items.Add(new OrderItem
                {
                    ProductId = product.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price,
                    Subtotal = subtotal
                });

                order.TotalAmount += subtotal;

                inventory.Quantity -= item.Quantity;
                inventory.LastUpdated = DateTime.Now;
            }

            _context.Orders.Add(order);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return CreatedAtAction(
                nameof(GetOrder),
                new { id = order.OrderId },
                order);
        }

        // PUT: api/Orders/5/status
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateOrderStatus(
            int id,
            [FromBody] string status)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null)
                return NotFound("Order not found.");

            var allowedStatuses = new[]
            {
                "Pending",
                "Completed",
                "Cancelled"
            };

            if (string.IsNullOrWhiteSpace(status) ||
                !allowedStatuses.Contains(status))
            {
                return BadRequest("Invalid order status.");
            }

            order.Status = status;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Orders/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            using var transaction =
                await _context.Database.BeginTransactionAsync();

            var order = await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
                return NotFound("Order not found.");

            // Check whether payment records exist
            bool hasPayments = await _context.Payments
                .AnyAsync(p => p.OrderId == id);

            if (hasPayments)
                return BadRequest(
                    "Cannot delete this order because payment records exist.");

            // Get product IDs
            var productIds = order.Items
                .Select(i => i.ProductId)
                .Distinct()
                .ToList();

            // Get inventory records
            var inventories = await _context.Inventory
                .Where(i => productIds.Contains(i.ProductId))
                .ToListAsync();

            // Validate inventory records
            if (inventories.Count != productIds.Count)
                return BadRequest(
                    "Inventory record missing for one or more products.");

            // Restore inventory quantities
            foreach (var item in order.Items)
            {
                var inventory = inventories.First(
                    i => i.ProductId == item.ProductId);

                inventory.Quantity += item.Quantity;
                inventory.LastUpdated = DateTime.Now;
            }

            // Delete order items
            _context.OrderItems.RemoveRange(order.Items);

            // Delete order
            _context.Orders.Remove(order);

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return NoContent();
        }
    }
}
 