using Shop.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Wallets;

namespace Shop.Infrastructure.Persistent.Ef.Customers.Wallets
{
    internal class WalletAccountConfiguration : IEntityTypeConfiguration<WalletAccount>
    {
        public void Configure(EntityTypeBuilder<WalletAccount> builder)
        {
            builder.ToTable(DatabaseTables.WalletAccounts.Name, DatabaseTables.WalletAccounts.Schema, table =>
                table.HasCheckConstraint("CK_WalletAccounts_Balance", "[Balance] >= 0"));
            builder.HasIndex(x => x.UserId).IsUnique();
            builder.HasOne<User>().WithOne().HasForeignKey<WalletAccount>(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
            builder.Property(x => x.Balance).HasPrecision(18, 2);
            builder.Property(x => x.Version).IsConcurrencyToken();
            builder.OwnsMany(x => x.Entries, entry =>
            {
                entry.ToTable(DatabaseTables.WalletEntries.Name, DatabaseTables.WalletEntries.Schema, table =>
                    table.HasCheckConstraint("CK_WalletEntries_Amount", "[Price] > 0"));
                entry.WithOwner().HasForeignKey("WalletAccountId");
                entry.HasKey(x => x.TransactionId);
                entry.Property(x => x.TransactionId).ValueGeneratedNever();
                entry.Property(x => x.Price).HasPrecision(18, 2);
                entry.Property(x => x.Description).HasMaxLength(500).IsRequired();
                entry.Property(x => x.Reference).HasMaxLength(150);
                entry.HasIndex(x => x.Reference).IsUnique().HasFilter("[Reference] IS NOT NULL");
            });
        }
    }
}
