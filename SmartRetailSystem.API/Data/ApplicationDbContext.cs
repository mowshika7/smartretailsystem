
using Microsoft.EntityFrameworkCore;
using SmartRetail.API.Models;

namespace SmartRetail.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Customer Management
        public DbSet<Customer> Customers { get; set; }

        // Sales & Order Management
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        // Payment Management
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Refund> Refunds { get; set; }

        // Product & Inventory Management
        public DbSet<Product> Products { get; set; }
        public DbSet<Inventory> Inventory { get; set; }
    }
}
