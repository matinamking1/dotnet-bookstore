using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Categories;

namespace Shop.Infrastructure.Persistent.Ef.Catalog.Books
{
    internal class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.ToTable("Books", "catalog");
            builder.Ignore(x => x.Images);
            builder.Ignore(x => x.Specifications);
            builder.HasIndex(b => b.Slug).IsUnique();
            builder.Property(b => b.Slug).IsRequired().HasMaxLength(200);
            builder.Property(b => b.Title).IsRequired().HasMaxLength(200);
            builder.Property(b => b.Description).IsRequired().HasMaxLength(20000);
            builder.Property(b => b.ImageName).IsRequired().HasMaxLength(110);
            builder.HasOne<Category>().WithMany().HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Category>().WithMany().HasForeignKey(x => x.SubCategoryId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Category>().WithMany().HasForeignKey(x => x.SecondarySubCategoryId).OnDelete(DeleteBehavior.Restrict);
            builder.OwnsOne(b => b.SeoData, config =>
            {
                config.Property(b => b.MetaDescription).HasMaxLength(500);
                config.Property(b => b.MetaTitle).HasMaxLength(500);
                config.Property(b => b.MetaKeyWords).HasMaxLength(500);
                config.Property(b => b.Canonical).HasMaxLength(2000);
                config.Property(b => b.Schema).HasMaxLength(20000);
            });
            builder.Navigation(x => x.SeoData).IsRequired();
            builder.OwnsMany(b => b.Authors, option =>
            {
                option.ToTable("BookAuthors", "catalog");
                option.WithOwner().HasForeignKey("BookId");
                option.Property(x => x.Name).HasMaxLength(200);
                option.HasKey("BookId", nameof(BookAuthor.Name));
            });
            builder.OwnsMany(b => b.ProductImages, option =>
            {
                option.ToTable("BookImages", "catalog");
                option.WithOwner().HasForeignKey(x => x.BookId);
                option.HasKey(x => x.Id);
                option.Property(x => x.Id).ValueGeneratedOnAdd();
                option.Property(b => b.ImageName).IsRequired().HasMaxLength(100);
                option.HasIndex(x => new { x.BookId, x.Sequence }).IsUnique();
            });
            builder.OwnsMany(b => b.ProductSpecifications, option =>
            {
                option.ToTable("BookSpecifications", "catalog");
                option.WithOwner().HasForeignKey(x => x.BookId);
                option.HasKey(x => x.Id);
                option.Property(x => x.Id).ValueGeneratedOnAdd();
                option.Property(b => b.Key).IsRequired().HasMaxLength(50);
                option.Property(b => b.Value).IsRequired().HasMaxLength(100);
                option.HasIndex(x => new { x.BookId, x.Key }).IsUnique();
            });
            builder.Navigation(x => x.ProductSpecifications).HasField("_productSpecification")
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
