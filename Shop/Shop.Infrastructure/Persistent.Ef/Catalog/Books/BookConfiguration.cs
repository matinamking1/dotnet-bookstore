using Shop.Infrastructure.Persistence;
using Shop.Domain.Shared.ValueObject;
using Shop.Infrastructure.Persistent.Ef.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Authors;
using Shop.Domain.Catalog.Categories;

namespace Shop.Infrastructure.Persistent.Ef.Catalog.Books
{
    internal class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.ToTable(DatabaseTables.Books.Name, DatabaseTables.Books.Schema);
            builder.HasIndex(b => b.Slug).IsUnique();
            builder.Property(b => b.Slug).HasConversion<SlugConverter>().IsRequired().HasMaxLength(Slug.MaximumLength);
            builder.Property(b => b.Title).IsRequired().HasMaxLength(200);
            builder.Property(b => b.Description).IsRequired().HasMaxLength(20000);
            builder.Property(b => b.ImageName).IsRequired().HasMaxLength(110);
            builder.HasOne<Category>().WithMany().HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Category>().WithMany().HasForeignKey(x => x.SubCategoryId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Category>().WithMany().HasForeignKey(x => x.SecondarySubCategoryId).OnDelete(DeleteBehavior.Restrict);
            builder.OwnsOne(b => b.SeoData, config =>
            {
                config.WithOwner().HasForeignKey("BookId");
                config.Property(b => b.MetaDescription).HasMaxLength(500);
                config.Property(b => b.MetaTitle).HasMaxLength(500);
                config.Property(b => b.MetaKeyWords).HasMaxLength(500);
                config.Property(b => b.Canonical).HasMaxLength(2000);
                config.Property(b => b.Schema).HasMaxLength(20000);
            });
            builder.Navigation(x => x.SeoData).IsRequired();
            builder.OwnsMany(b => b.Authors, option =>
            {
                option.ToTable(DatabaseTables.BookAuthors.Name, DatabaseTables.BookAuthors.Schema);
                option.WithOwner().HasForeignKey("BookId");
                option.HasKey("BookId", nameof(BookAuthor.AuthorId));
                option.HasIndex(x => x.AuthorId);
                option.HasOne<Author>().WithMany().HasForeignKey(x => x.AuthorId).OnDelete(DeleteBehavior.Restrict);
            });
            builder.OwnsMany(b => b.Images, option =>
            {
                option.ToTable(DatabaseTables.BookImages.Name, DatabaseTables.BookImages.Schema);
                option.WithOwner().HasForeignKey("BookId");
                option.HasKey(x => x.Id);
                option.Property(x => x.Id).ValueGeneratedOnAdd();
                option.Property(b => b.ImageName).IsRequired().HasMaxLength(100);
                option.HasIndex(x => new { x.BookId, x.Sequence }).IsUnique();
            });
            builder.OwnsMany(b => b.Specifications, option =>
            {
                option.ToTable(DatabaseTables.BookSpecifications.Name, DatabaseTables.BookSpecifications.Schema);
                option.WithOwner().HasForeignKey("BookId");
                option.HasKey(x => x.Id);
                option.Property(x => x.Id).ValueGeneratedOnAdd();
                option.Property(b => b.Key).IsRequired().HasMaxLength(50);
                option.Property(b => b.Value).IsRequired().HasMaxLength(100);
                option.HasIndex(x => new { x.BookId, x.Key }).IsUnique();
            });
            builder.Navigation(x => x.Images).HasField("_images")
                .UsePropertyAccessMode(PropertyAccessMode.Field);
            builder.Navigation(x => x.Specifications).HasField("_specifications")
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
