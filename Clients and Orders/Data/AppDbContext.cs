using Clients_and_Orders.Models;
using Microsoft.EntityFrameworkCore;

namespace Clients_and_Orders.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Order> Orders { get; set; }
        public DbSet<Client> Clients { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Регистрируем enum для PostgreSQL
            modelBuilder.HasPostgresEnum<OrderStatus>("public", "order_status");

            // Указываем имена таблиц как в БД
            modelBuilder.Entity<Client>().ToTable("client");
            modelBuilder.Entity<Order>().ToTable("orders");

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Client)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.ClientId);
        }
    }
}