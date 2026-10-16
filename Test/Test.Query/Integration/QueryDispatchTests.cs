using Common.Query;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Shop.Query;
using Test.Query.Support;

namespace Test.Query.Integration
{
    public class QueryDispatchTests : IClassFixture<SqlTestDatabase>
    {
        private readonly SqlTestDatabase _database;
        public QueryDispatchTests(SqlTestDatabase database) => _database = database;
        public static IEnumerable<object[]> Cases() => QueryCases.Names();

        [SqlServerTheory]
        [MemberData(nameof(Cases))]
        public async Task Every_query_dispatches_against_real_sql_and_returns_populated_dto_without_tracking(string name)
        {
            await using var session = await _database.OpenSession();
            var result = await session.Get<IMediator>().Send(QueryCases.All(_database)[name]());
            Assert.NotNull(result);
            Assert.Empty(session.Context.ChangeTracker.Entries());
            var json = System.Text.Json.JsonSerializer.Serialize(result, result.GetType());
            Assert.DoesNotContain("test-hash", json);
            Assert.DoesNotContain("Password", json);
            var total = result.GetType().GetProperty("TotalCount")?.GetValue(result) ?? result.GetType().GetProperty("EntityCount")?.GetValue(result);
            if (total != null) Assert.True(Convert.ToInt32(total) > 0);
            if (result is System.Collections.ICollection collection) Assert.True(collection.Count > 0);
            var id = result.GetType().GetProperty("Id")?.GetValue(result);
            if (id is long value) Assert.True(value > 0);
            Assert.Equal(0, await session.Context.SaveChangesAsync());
        }

        [Fact]
        public void Dispatch_cases_cover_every_concrete_query_request()
        {
            var types = typeof(QueryBootstrapper).Assembly.GetTypes().Where(type => !type.IsAbstract && !type.IsInterface &&
                type.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IQuery<>))).ToHashSet();
            Assert.True(types.SetEquals(QueryCases.All().Values.Select(create => create().GetType())));
        }
    }
}
