
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using SmartRetailSystem.API.Data;

namespace SmartRetailSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReportsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Reports/sales-summary
        [HttpGet("sales-summary")]
        public async Task<IActionResult> GetSalesSummary()
        {
            var connection = _context.Database.GetDbConnection();

            bool shouldClose =
                connection.State == ConnectionState.Closed;

            try
            {
                if (shouldClose)
                    await connection.OpenAsync();

                using var command = connection.CreateCommand();

                command.CommandText = @"
                    SELECT
                        COUNT(*) AS TotalOrders,
                        COALESCE(SUM(TotalAmount), 0) AS TotalRevenue,
                        COALESCE(AVG(TotalAmount), 0) AS AverageOrderValue
                    FROM Orders;
                ";

                using var reader = await command.ExecuteReaderAsync();

                await reader.ReadAsync();

                return Ok(new
                {
                    totalOrders = Convert.ToInt32(
                        reader["TotalOrders"]),

                    totalRevenue = Convert.ToDecimal(
                        reader["TotalRevenue"]),

                    averageOrderValue = Convert.ToDecimal(
                        reader["AverageOrderValue"])
                });
            }
            finally
            {
                if (shouldClose)
                    await connection.CloseAsync();
            }
        }

        [HttpGet("payment-summary")]
        public async Task<IActionResult> GetPaymentSummary()
        {
            var connection = _context.Database.GetDbConnection();

            bool shouldClose = connection.State == ConnectionState.Closed;

            try
            {
                if (shouldClose)
                    await connection.OpenAsync();

                using var command = connection.CreateCommand();

                command.CommandText = @"
            SELECT
                PaymentMethod,
                PaymentStatus,
                COUNT(*) AS TotalPayments,
                COALESCE(SUM(Amount), 0) AS TotalAmount
            FROM Payments
            GROUP BY PaymentMethod, PaymentStatus
            ORDER BY PaymentMethod, PaymentStatus;
        ";

                using var reader = await command.ExecuteReaderAsync();

                var results = new List<object>();

                while (await reader.ReadAsync())
                {
                    results.Add(new
                    {
                        paymentMethod = reader["PaymentMethod"].ToString(),
                        paymentStatus = reader["PaymentStatus"].ToString(),
                        totalPayments = Convert.ToInt32(reader["TotalPayments"]),
                        totalAmount = Convert.ToDecimal(reader["TotalAmount"])
                    });
                }

                return Ok(results);
            }
            finally
            {
                if (shouldClose)
                    await connection.CloseAsync();
            }
        }

        [HttpGet("refund-summary")]
        public async Task<IActionResult> GetRefundSummary()
        {
            var connection = _context.Database.GetDbConnection();

            bool shouldClose = connection.State == ConnectionState.Closed;

            try
            {
                if (shouldClose)
                    await connection.OpenAsync();

                using var command = connection.CreateCommand();

                command.CommandText = @"
            SELECT
                RefundStatus,
                COUNT(*) AS TotalRefunds,
                COALESCE(SUM(Amount), 0) AS TotalRefundAmount
            FROM Refunds
            GROUP BY RefundStatus
            ORDER BY RefundStatus;
        ";

                using var reader = await command.ExecuteReaderAsync();

                var results = new List<object>();

                while (await reader.ReadAsync())
                {
                    results.Add(new
                    {
                        refundStatus = reader["RefundStatus"].ToString(),
                        totalRefunds = Convert.ToInt32(reader["TotalRefunds"]),
                        totalRefundAmount = Convert.ToDecimal(
                            reader["TotalRefundAmount"])
                    });
                }

                return Ok(results);
            }
            finally
            {
                if (shouldClose)
                    await connection.CloseAsync();
            }
        }

        [HttpGet("product-summary")]
        public async Task<IActionResult> GetProductSummary()
        {
            var connection = _context.Database.GetDbConnection();

            bool shouldClose = connection.State == ConnectionState.Closed;

            try
            {
                if (shouldClose)
                    await connection.OpenAsync();

                using var command = connection.CreateCommand();

                command.CommandText = @"
            SELECT
                p.ProductId,
                p.ProductName,
                COALESCE(SUM(oi.Quantity), 0) AS TotalQuantitySold,
                COALESCE(SUM(oi.Subtotal), 0) AS TotalRevenue
            FROM Products p
            LEFT JOIN OrderItems oi
                ON p.ProductId = oi.ProductId
            GROUP BY p.ProductId, p.ProductName
            ORDER BY TotalQuantitySold DESC;
        ";

                using var reader = await command.ExecuteReaderAsync();

                var results = new List<object>();

                while (await reader.ReadAsync())
                {
                    results.Add(new
                    {
                        productId = Convert.ToInt32(reader["ProductId"]),
                        productName = reader["ProductName"].ToString(),
                        totalQuantitySold = Convert.ToInt32(
                            reader["TotalQuantitySold"]),
                        totalRevenue = Convert.ToDecimal(
                            reader["TotalRevenue"])
                    });
                }

                return Ok(results);
            }
            finally
            {
                if (shouldClose)
                    await connection.CloseAsync();
            }
        }



    }
}
