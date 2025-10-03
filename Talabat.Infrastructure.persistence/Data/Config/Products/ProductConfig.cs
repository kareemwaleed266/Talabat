using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Talabat.Domain.Entities.Product;
using Talabat.Infrastructure.persistence.Data.Config.Base;

namespace Talabat.Infrastructure.persistence.Data.Config.Products
{
    public class ProductConfig : BaseAuditableEntityConfig<Product, int>
    {
        override public void Configure(EntityTypeBuilder<Product> builder)
        {
            base.Configure(builder);
            builder.Property(p => p.Name).IsRequired().HasMaxLength(100);
            builder.Property(p => p.Description).IsRequired();
            builder.Property(p => p.Price).HasColumnType("decimal(9,2)");
            builder.HasOne(p => p.Brand).WithMany().HasForeignKey(p => p.BrandId).OnDelete(DeleteBehavior.SetNull);
            builder.HasOne(p => p.Category).WithMany().HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.SetNull);
        }
    }
}
