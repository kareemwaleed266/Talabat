using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Talabat.Domain.Entities.Product;
using Talabat.Infrastructure.persistence.Data.Config.Base;

namespace Talabat.Infrastructure.persistence.Data.Config.Products
{
    public class ProductBrandConfig : BaseAuditableEntityConfig<ProductBrand, int>
    {
        public override void Configure(EntityTypeBuilder<ProductBrand> builder)
        {
            base.Configure(builder);

            builder.Property(b => b.Name).IsRequired().HasMaxLength(100);
        }
    }
}
