using Domain.Entities.Customer;
using Domain.Entities.Order;
using Domain.Entities.Product;
using Domain.Entities.User;
using Infrastructure.Persistence.Outbox;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Customer> Customers { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
            modelBuilder.Entity<OrderItem>().OwnsOne(oi => oi.Price);
            modelBuilder.Entity<OutboxMessage>();
        }

    }
}
