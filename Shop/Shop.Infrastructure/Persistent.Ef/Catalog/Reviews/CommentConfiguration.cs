using Shop.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.Catalog.Reviews;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Customers.Users;

namespace Shop.Infrastructure.Persistent.Ef.Catalog.Reviews
{
    internal class CommentConfiguration : IEntityTypeConfiguration<Comment>
    {
        public void Configure(EntityTypeBuilder<Comment> builder)
        {
            builder.ToTable(DatabaseTables.Comments.Name, DatabaseTables.Comments.Schema);

            builder.HasKey(x => x.Id);

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<Book>()
                .WithMany()
                .HasForeignKey(x => x.BookId).OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.Text)
                .IsRequired()
                .HasMaxLength(4000);
        }
    }
}
