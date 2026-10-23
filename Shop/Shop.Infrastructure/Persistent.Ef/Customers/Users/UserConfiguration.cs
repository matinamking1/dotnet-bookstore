using Shop.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.Customers.Users;
using Shop.Domain.Geography.Cities;
using Shop.Domain.Identity.Roles;

namespace Shop.Infrastructure.Persistent.Ef.Customers.Users
{
    internal class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable(DatabaseTables.Users.Name, DatabaseTables.Users.Schema);
            builder.HasIndex(x => x.Email).IsUnique();
            builder.HasIndex(x => x.PhoneNumber).IsUnique().HasFilter("[PhoneNumber] IS NOT NULL");
            builder.Property(x => x.Email).HasMaxLength(256).IsRequired();
            builder.Property(x => x.PhoneNumber).HasMaxLength(11).IsRequired(false);
            builder.Property(x => x.Name).HasMaxLength(80);
            builder.Property(x => x.Family).HasMaxLength(80);
            builder.Property(x => x.AvatarName).HasMaxLength(120).IsRequired();
            builder.Property(x => x.Password).HasMaxLength(512).IsRequired();
            builder.Property(x => x.Version).IsConcurrencyToken();
            builder.OwnsMany(x => x.Addresses, address =>
            {
                address.ToTable(DatabaseTables.Addresses.Name, DatabaseTables.Addresses.Schema);
                address.WithOwner().HasForeignKey("UserId");
                address.HasKey(x => x.Id);
                address.Property(x => x.Id).ValueGeneratedOnAdd();
                address.HasOne<City>().WithMany().HasForeignKey(x => x.CityId).OnDelete(DeleteBehavior.Restrict);
                address.Property(x => x.Name).HasMaxLength(50).IsRequired();
                address.Property(x => x.Family).HasMaxLength(50).IsRequired();
                address.Property(x => x.PhoneNumber).HasMaxLength(11).IsRequired();
                address.Property(x => x.NationalCode).HasMaxLength(10).IsRequired();
                address.Property(x => x.PostalCode).HasMaxLength(10).IsRequired();
                address.Property(x => x.PostalAddress).HasMaxLength(500).IsRequired();
            });
            builder.OwnsMany(x => x.Roles, role =>
            {
                role.ToTable(DatabaseTables.UserRoles.Name, DatabaseTables.UserRoles.Schema);
                role.WithOwner().HasForeignKey("UserId");
                role.HasKey(x => x.Id);
                role.Property(x => x.Id).ValueGeneratedOnAdd();
                role.HasIndex(x => new { x.UserId, x.RoleId }).IsUnique();
                role.HasOne<Role>().WithMany().HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
