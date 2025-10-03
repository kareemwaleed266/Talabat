
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Talabat.Infrastructure.persistence.Data.Config.Base
{
    public class BaseAuditableEntityConfig<TEntity, TKey> : BaseEntityConfig<TEntity, TKey> where TEntity : BaseAuditableEntity<TKey> where TKey : IEquatable<TKey>
    {
        public override void Configure(EntityTypeBuilder<TEntity> builder)
        {
            base.Configure(builder);
            builder.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            builder.Property(e => e.LastModifiedAt).HasComputedColumnSql("GETUTCDATE()");
        }
    }
}
