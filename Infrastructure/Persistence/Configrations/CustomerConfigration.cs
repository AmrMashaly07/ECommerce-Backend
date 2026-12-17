using Domain.Entities.Customer;
using Domain.Entities.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configrations;

public class CustomerConfigration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.HasKey(c => c.Id);
        builder.HasOne<User>()
            .WithOne()
            .HasForeignKey<Customer>(c => c.UserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
        builder.Property(c => c.Email)
            .HasConversion(
               email => email != null ? email.Value : null,
            value => value != null ? Email.Create(value).Value : null)
            .IsRequired();

        builder.HasIndex(c => c.UserId)
            .IsUnique();
    }
}
