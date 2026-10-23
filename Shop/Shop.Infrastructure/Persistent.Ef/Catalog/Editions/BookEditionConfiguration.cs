using Shop.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Editions;

namespace Shop.Infrastructure.Persistent.Ef.Catalog.Editions
{
    internal class BookEditionConfiguration : IEntityTypeConfiguration<BookEdition>
    {
        public void Configure(EntityTypeBuilder<BookEdition> builder)
        {
            builder.ToTable(DatabaseTables.BookEditions.Name, DatabaseTables.BookEditions.Schema, table =>
            {
                table.HasCheckConstraint("CK_BookEditions_Numbers", "[PageCount] > 0 AND [EditionNumber] > 0 AND [PublicationYear] BETWEEN 1 AND 9999");
                table.HasCheckConstraint("CK_BookEditions_Format", "[Format] BETWEEN 0 AND 2");
            });
            builder.HasOne<Book>().WithMany().HasForeignKey(x => x.BookId).OnDelete(DeleteBehavior.Restrict);
            builder.Property(x => x.Isbn).HasMaxLength(13).IsUnicode(false);
            builder.HasIndex(x => x.Isbn).IsUnique().HasFilter("[Isbn] IS NOT NULL");
            builder.Property(x => x.Publisher).IsRequired().HasMaxLength(200);
            builder.Property(x => x.Translator).HasMaxLength(200);
            builder.Property(x => x.Language).IsRequired().HasMaxLength(50);
        }
    }
}
