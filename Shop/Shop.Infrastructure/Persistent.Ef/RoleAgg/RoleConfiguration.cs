using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.Identity.Roles;

namespace Shop.Infrastructure.Persistent.Ef.RoleAgg
{
    internal class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable("Roles", "role");
            builder.HasIndex(x => x.Title).IsUnique();
            builder.Property(b => b.Title)
                .IsRequired()
                .HasMaxLength(60);

            builder.OwnsMany(b => b.RolePermissions, option => { option.ToTable("RolePermissions", "role"); });
        }
    }
}