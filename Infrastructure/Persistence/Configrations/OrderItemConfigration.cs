using Domain.Entities.Order;
using Domain.Entities.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configrations;

public class OrderItemConfigration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
       builder.HasKey(x => x.Id);
        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey(oi=>oi.ProductId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
        builder.UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.HasOne<Order>()
            .WithMany(o => o.OrderItems)
            .HasForeignKey(oi => oi.OrderId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
