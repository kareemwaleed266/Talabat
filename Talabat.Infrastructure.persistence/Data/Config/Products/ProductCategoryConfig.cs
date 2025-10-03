using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Domain.Entities.Product;
using Talabat.Infrastructure.persistence.Data.Config.Base;

namespace Talabat.Infrastructure.persistence.Data.Config.Products
{
    public class ProductCategoryConfig : BaseAuditableEntityConfig<ProductCategory, int>
    {
        public override void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<ProductCategory> builder)
        {
            base.Configure(builder);
            builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
        }
    }
}
