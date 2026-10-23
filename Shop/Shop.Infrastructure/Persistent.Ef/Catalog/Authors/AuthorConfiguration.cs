using Shop.Infrastructure.Persistence;
using Shop.Domain.Shared.ValueObject;
using Shop.Infrastructure.Persistent.Ef.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.Catalog.Authors;

namespace Shop.Infrastructure.Persistent.Ef.Catalog.Authors
{
    internal sealed class AuthorConfiguration : IEntityTypeConfiguration<Author>
    {
        public void Configure(EntityTypeBuilder<Author> builder)
        {
            builder.ToTable(DatabaseTables.Authors.Name, DatabaseTables.Authors.Schema);
            builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
            builder.Property(x => x.Slug).HasConversion<SlugConverter>().IsRequired().HasMaxLength(Slug.MaximumLength);
            builder.HasIndex(x => x.Slug).IsUnique();
            builder.Property(x => x.Biography).HasMaxLength(20000);
            builder.Property(x => x.Version).IsConcurrencyToken();
        }
    }
}
