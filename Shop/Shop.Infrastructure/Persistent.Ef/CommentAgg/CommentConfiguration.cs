using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.Catalog.Reviews;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Customers.Users;

namespace Shop.Infrastructure.Persistent.Ef.CommentAgg
{
    internal class CommentConfiguration : IEntityTypeConfiguration<Comment>
    {
        public void Configure(EntityTypeBuilder<Comment> builder)
        {
            builder.ToTable("Comments", "comment");

            builder.HasKey(x => x.Id);

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.UserId);

            builder.HasOne<Book>()
                .WithMany()
                .HasForeignKey(x => x.BookId);

            builder.Property(x => x.Text)
                .IsRequired()
                .HasMaxLength(4000);
        }
    }
}