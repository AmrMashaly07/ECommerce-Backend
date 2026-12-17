using Domain.Entities.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configrations
{
    public class ProductConfigration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.OwnsOne(p => p.Price);
            builder.Property(product => product.Sku)
                .HasConversion(
                    sku =>sku!=null ? sku.Value : null,
                    value => value != null ? Sku.Create(value) : null);
        }
    }
}
