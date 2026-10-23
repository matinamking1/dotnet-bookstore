using Shop.Domain.Sales.Orders.Policies;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Shop.Domain.Sales.Orders;
using Shop.Domain.Sales.Orders.ValueObject;
using Shop.Infrastructure;
using Shop.Query;
using Shop.Query.Security;
using Test.Query.Support;

namespace Test.Query.Common
{
    public class QueryBoundaryTests
    {
        public static IEnumerable<object[]> Cases() => QueryCases.Names();
        private static ServiceProvider Provider(bool administrator = true)
        {
            var services = new ServiceCollection();
            InfrastructureBootstrapper.Init(services, "Server=(localdb)\\MSSQLLocalDB;Database=MustNotConnect;Integrated Security=true",
                new CheckoutPolicy(new ShippingMethod("Post", 100), TimeSpan.FromMinutes(15)));
            if (administrator) services.AddSingleton<IQueryIdentity>(new TestIdentity { UserId = 1, SellerId = 1, IsAdministrator = true });
            QueryBootstrapper.Init(services);
            return services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
        }

        [Theory]
        [MemberData(nameof(Cases))]
        public async Task Every_handler_propagates_pre_cancellation_without_connecting_to_sql(string name)
        {
            await using var provider = Provider(); using var scope = provider.CreateScope();
            using var source = new CancellationTokenSource(); source.Cancel();
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => scope.ServiceProvider.GetRequiredService<IMediator>()
                .Send(QueryCases.All()[name](), source.Token));
        }

        [Theory]
        [MemberData(nameof(Cases))]
        public async Task Every_handler_rejects_invalid_identity_or_paging_before_connecting(string name)
        {
            //Arrange
            await using var provider = Provider(); using var scope = provider.CreateScope();
            var request = QueryCases.All()[name]();
            var page = request.GetType().GetProperty("Page");
            if (page != null) page.SetValue(request, 0);
            else if (request.GetType().GetProperty("FilterParams")?.GetValue(request) is global::Common.Query.Pagination.PaginationParameters filter)
                filter.PageId = 0;
            else
            {
                var id = request.GetType().GetProperties().First(x => x.PropertyType == typeof(long) && (x.Name.EndsWith("Id") || x.Name == "Id"));
                id.SetValue(request, 0L);
            }
            //Acct
            Func<Task> action = () => scope.ServiceProvider.GetRequiredService<IMediator>().Send(request);

            //Assert
            await Assert.ThrowsAnyAsync<ArgumentException>(action);
        }

        [Theory]
        [InlineData("books")]
        [InlineData("users")]
        [InlineData("user")]
        [InlineData("wallet")]
        [InlineData("wishlist")]
        [InlineData("matches")]
        [InlineData("seller-profile")]
        [InlineData("seller-listings")]
        [InlineData("roles")]
        [InlineData("role")]
        [InlineData("order")]
        [InlineData("orders")]
        public async Task Private_handlers_deny_anonymous_access_before_reading_data(string name)
        {
            await using var provider = Provider(false); using var scope = provider.CreateScope();
            await Assert.ThrowsAsync<QueryAccessDeniedException>(() => scope.ServiceProvider.GetRequiredService<IMediator>().Send(QueryCases.All()[name]()));
        }

        [Fact]
        public void Access_rules_distinguish_owner_seller_and_administrator()
        {
            var identity = new TestIdentity { UserId = 10, SellerId = 20 };
            var access = new QueryAccess(identity);
            access.RequireUser(10); access.RequireSeller(20); Assert.Equal(10, access.ScopeUser(null));
            Assert.Throws<QueryAccessDeniedException>(() => access.RequireUser(11));
            Assert.Throws<QueryAccessDeniedException>(() => access.RequireSeller(21));
            Assert.Throws<QueryAccessDeniedException>(() => access.RequireAdministrator());
            Assert.Throws<ArgumentOutOfRangeException>(() => access.RequireUser(0));
            identity.IsAdministrator = true;
            access.RequireUser(11); access.RequireSeller(21); access.RequireAdministrator(); Assert.Null(access.ScopeUser(null));
        }

        [Fact]
        public void Public_dtos_do_not_expose_entities_or_domain_value_objects()
        {
            var dtos = typeof(QueryBootstrapper).Assembly.GetTypes().Where(t => t.IsPublic && t.Name.EndsWith("Dto"));
            foreach (var dto in dtos)
                foreach (var property in dto.GetProperties())
                {
                    var type = property.PropertyType;
                    Assert.False(type.Assembly.GetName().Name == "Shop.Domain" && type.IsClass, dto.Name + "." + property.Name);
                }
        }
    }
}

