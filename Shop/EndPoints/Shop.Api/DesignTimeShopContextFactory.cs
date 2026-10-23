using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Shop.Infrastructure.Persistent.Ef;
namespace Shop.Api
{
    public sealed class DesignTimeShopContextFactory : IDesignTimeDbContextFactory<ShopContext>
    {
        public ShopContext CreateDbContext(string[] args) => new(new DbContextOptionsBuilder<ShopContext>()
            .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=ScriptOnly;Integrated Security=true").Options);
    }
}
