using Microsoft.EntityFrameworkCore;
using SmartRetail.API.Models;
using SmartRetailSystem.API.Models;

namespace SmartRetailSystem.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Supplier> Suppliers { get; set; }

        public DbSet<Inventory> Inventories { get; set; }
        public DbSet<StockActivity> StockActivities { get; set; }
        public DbSet<Attendance> Attendances { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Map existing SQL Server table
            modelBuilder.Entity<Inventory>()
                .ToTable("Inventory");

            // Product price precision
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(10, 2);

            // Product - Category
            modelBuilder.Entity<Product>()
                .HasOne<Category>()
                .WithMany()
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Product - Supplier
            modelBuilder.Entity<Product>()
                .HasOne<Supplier>()
                .WithMany()
                .HasForeignKey(p => p.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            // Inventory - Product
            modelBuilder.Entity<Inventory>()
                .HasOne<Product>()
                .WithOne()
                .HasForeignKey<Inventory>(i => i.ProductId);
        }
    }
}