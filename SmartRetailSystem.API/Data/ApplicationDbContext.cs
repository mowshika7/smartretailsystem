using Microsoft.EntityFrameworkCore;
using SmartRetailSystem.API.Models;
using SmartRetail.API.Models;

namespace SmartRetailSystem.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Admin Authentication
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }

        // Staff Management
        public DbSet<StaffProfile> StaffProfiles { get; set; }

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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Role>()
                .HasIndex(r => r.RoleName)
                .IsUnique();

            modelBuilder.Entity<StaffProfile>()
                .HasOne<User>()
                .WithOne()
                .HasForeignKey<StaffProfile>(s => s.UserId);
        }
    }
}