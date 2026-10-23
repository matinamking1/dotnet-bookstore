using Shop.Infrastructure.Persistence;
using Shop.Domain.Shared.ValueObject;
using Shop.Infrastructure.Persistent.Ef.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.Catalog.Categories;

namespace Shop.Infrastructure.Persistent.Ef.Catalog.Categories
{
    internal class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable(DatabaseTables.Categories.Name, DatabaseTables.Categories.Schema);
            builder.Ignore(x => x.Children);

            builder.HasKey(x => x.Id);

            builder.HasIndex(b => b.Slug)
                .IsUnique();

            builder.Property(b => b.Slug).HasConversion<SlugConverter>()
                .IsRequired()
                .HasMaxLength(Slug.MaximumLength);

            builder.Property(b => b.Title).HasMaxLength(200)
                .IsRequired();

            builder
                .HasMany(b => b.Childes)
                .WithOne()
                .HasForeignKey(b => b.ParentId).OnDelete(DeleteBehavior.Restrict);

            builder.OwnsOne(b => b.SeoData, config =>
            {
                config.WithOwner().HasForeignKey("CategoryId");
                config.Property(b => b.MetaDescription)
                    .HasMaxLength(500)
                    .HasColumnName("MetaDescription");

                config.Property(b => b.MetaTitle)
                    .HasMaxLength(500)
                    .HasColumnName("MetaTitle");

                config.Property(b => b.MetaKeyWords)
                    .HasMaxLength(500)
                    .HasColumnName("MetaKeyWords");

                config.Property(b => b.IndexPage)
                    .HasColumnName("IndexPage");

                config.Property(b => b.Canonical)
                    .HasMaxLength(500)
                    .HasColumnName("Canonical");

                config.Property(b => b.Schema)
                    .HasColumnName("Schema");
            });
        }
    }
}