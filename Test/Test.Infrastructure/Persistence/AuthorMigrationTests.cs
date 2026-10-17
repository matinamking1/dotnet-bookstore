using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Shop.Infrastructure.Persistent.Ef;
using Test.Infrastructure.Support;

namespace Test.Infrastructure.Persistence
{
    public class AuthorMigrationTests : IAsyncLifetime
    {
        private readonly SqlTestDatabase _database = new();
        public Task InitializeAsync() => _database.InitializeAsync();
        public Task DisposeAsync() => _database.DisposeAsync();

        [SqlServerFact]
        public async Task Legacy_names_require_explicit_identity_mapping_and_are_not_deleted()
        {
            using var scope = _database.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ShopContext>();
            var migrator = context.GetService<IMigrator>();
            await context.Database.ExecuteSqlRawAsync("DELETE FROM [catalog].[BookAuthors]; DELETE FROM [catalog].[Authors]");
            await migrator.MigrateAsync("20261016081348_CompleteDomainRelationships");
            await context.Database.ExecuteSqlInterpolatedAsync(
                $"INSERT INTO [catalog].[BookAuthors] ([BookId],[Name]) VALUES ({_database.BookId},N'Legacy author')");
            var error = await Assert.ThrowsAsync<SqlException>(() => migrator.MigrateAsync());
            Assert.Equal(51003, error.Number);
            Assert.Equal(2, (await context.Database.GetAppliedMigrationsAsync()).Count());
            Assert.Equal("Legacy author", await context.Database.GetDbConnection()
                .QuerySingleAsync<string>("SELECT [Name] FROM [catalog].[BookAuthors]"));
        }
    }
}
