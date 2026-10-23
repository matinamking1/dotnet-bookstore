using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistence;
using Shop.Infrastructure.Persistent.Ef;

namespace Test.Infrastructure.Persistence
{
    public class DatabaseTablesTests
    {
        [Fact]
        public void Definitions_WhenComparedWithModel_CoverEveryPhysicalTableWithExactNames()
        {
            //Arrange
            using var context = CreateContext();
            var definitions = typeof(DatabaseTables).GetNestedTypes().Select(type =>
            {
                var name = (string?)type.GetField("Name")?.GetRawConstantValue()
                           ?? throw new InvalidOperationException("Table name is missing.");
                var schema = (string?)type.GetField("Schema")?.GetRawConstantValue() ?? "dbo";
                return (Name: name, Schema: schema,
                    Qualified: (string?)type.GetProperty("QualifiedName")?.GetValue(null));
            }).ToArray();

            //Acct
            var modelTables = context.Model.GetRelationalModel().Tables
                .Select(table => (Name: table.Name, Schema: table.Schema ?? "dbo")).ToHashSet();
            var declaredTables = definitions.Select(table => (table.Name, table.Schema)).ToHashSet();

            //Assert
            Assert.NotEmpty(definitions);
            Assert.Equal(definitions.Length, declaredTables.Count);
            Assert.True(modelTables.SetEquals(declaredTables));
            foreach (var table in definitions)
                Assert.Equal($"[{table.Schema}].[{table.Name}]", table.Qualified);
        }

        [Fact]
        public void Model_WhenUsingSharedTableNames_DoesNotRequireMigration()
        {
            //Arrange
            using var context = CreateContext();

            //Acct
            var changed = context.Database.HasPendingModelChanges();

            //Assert
            Assert.False(changed);
        }

        private static ShopContext CreateContext() => new(new DbContextOptionsBuilder<ShopContext>()
            .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=ModelOnly;Integrated Security=true")
            .Options);
    }
}
