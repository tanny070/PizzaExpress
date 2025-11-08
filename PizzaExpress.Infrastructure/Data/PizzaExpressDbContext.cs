using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata;
using PizzaExpress.Core.Entities;
using PizzaExpress.Core.Enum;

namespace PizzaExpress.Infrastructure.Data
{
    public class PizzaExpressDbContext : DbContext
    {
        public PizzaExpressDbContext(DbContextOptions<PizzaExpressDbContext> options)
            : base(options)
        {
        }

        public DbSet<Pizza> Pizzas { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Order entity
            modelBuilder.Entity<Order>(entity =>
            {
                // Set unique index on OrderCode
                entity.HasIndex(o => o.OrderCode)
                     .IsUnique();

                // Configure OrderStatus as string
                entity.Property(o => o.OrderStatus)
                     .HasConversion(
                         v => v.ToString(),
                         v => (OrderStatus)Enum.Parse(typeof(OrderStatus), v));

                // Configure relationship with Customer
                entity.HasOne(o => o.Customer)
                     .WithMany()
                     .HasForeignKey(o => o.CustomerId);

                // Configure relationship with OrderItems
                entity.HasMany(o => o.OrderItems)
                     .WithOne(oi => oi.Order)
                     .HasForeignKey(oi => oi.OrderId);
            });

            // Configure Pizza entity
            modelBuilder.Entity<Pizza>()
                .Property(p => p.Price);

            // Configure OrderItem entity
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Pizza)
                .WithMany()
                .HasForeignKey(oi => oi.PizzaId);
        }
    }
}