using Shop.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.Identity.Roles;

namespace Shop.Infrastructure.Persistent.Ef.Identity.Roles
{
    internal class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable(DatabaseTables.Roles.Name, DatabaseTables.Roles.Schema);
            builder.HasIndex(x => x.Title).IsUnique();
            builder.Property(b => b.Title)
                .IsRequired()
                .HasMaxLength(60);

            builder.OwnsMany(b => b.RolePermissions, option =>
            {
                option.ToTable(DatabaseTables.RolePermissions.Name, DatabaseTables.RolePermissions.Schema);
                option.WithOwner().HasForeignKey("RoleId");
                option.HasKey("RoleId", nameof(RolePermission.Id));
                option.Property(x => x.Id).ValueGeneratedOnAdd();
            });
            builder.Navigation(x => x.RolePermissions).HasField("_rolePermission")
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
