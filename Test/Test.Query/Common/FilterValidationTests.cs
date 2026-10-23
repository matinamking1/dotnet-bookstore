using Shop.Query.Catalog.Reviews.Index;
using Shop.Query.Catalog.Reviews.Index.Filters;
using Shop.Query.Sales.Orders.Index;
using Shop.Query.Sales.Orders.Index.Filters;
using Shop.Query.Catalog.Books.Index.Search;
using Shop.Domain.Sales.Orders.Policies;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Shop.Domain.Marketplace.Listings.Enums;
using Shop.Domain.Sales.Orders;
using Shop.Domain.Sales.Orders.ValueObject;
using Shop.Infrastructure;
using Shop.Query;
using Shop.Query.Catalog;
using Test.Query.Support;

namespace Test.Query.Common
{
    public class FilterValidationTests
    {
        public static IEnumerable<object[]> InvalidFilters()
        {
            yield return new object[] { new SearchBooksQuery(MaximumPrice: 0m) };
            yield return new object[] { new SearchBooksQuery(MaximumPrice: -1m) };
            yield return new object[] { new SearchBooksQuery(MaximumPrice: 0.001m) };
            yield return new object[] { new SearchBooksQuery(MaximumPrice: 10000000000000000m) };
            yield return new object[] { new SearchBooksQuery(Condition: (BookCondition)99) };
            yield return new object[] { new SearchBooksQuery(Text: new string('x', 201)) };
            yield return new object[] { new GetCommentsQuery(new CommentFilterParam { UserId = 0 }) };
            yield return new object[] { new GetCommentsQuery(new CommentFilterParam { BookId = 0 }) };
            yield return new object[] { new GetCommentsQuery(new CommentFilterParam { CommentStatus = (Shop.Domain.Catalog.Reviews.Enums.CommentStatus)99 }) };
            yield return new object[] { new GetOrdersQuery(new OrderFilterParam { OrderStatus = (Shop.Domain.Sales.Orders.Enums.OrderStatus)99 }) };
            yield return new object[] { new GetOrdersQuery(new OrderFilterParam { StartDate = DateTime.Today, EndDate = DateTime.Today.AddDays(-1) }) };
            yield return new object[] { new GetCommentsQuery(new CommentFilterParam { StartDate = DateTime.Today, EndDate = DateTime.Today.AddDays(-1) }) };
        }

        [Theory]
        [MemberData(nameof(InvalidFilters))]
        public async Task Invalid_filters_fail_before_database_io(IBaseRequest request)
        {
            //Arrange
            var services = new ServiceCollection();
            InfrastructureBootstrapper.Init(services, "Server=(localdb)\\MSSQLLocalDB;Database=MustNotConnect;Integrated Security=true",
                new CheckoutPolicy(new ShippingMethod("Post", 100), TimeSpan.FromMinutes(15)));
            services.AddSingleton<Shop.Query.Security.IQueryIdentity>(new TestIdentity { IsAdministrator = true });
            QueryBootstrapper.Init(services);
            await using var provider = services.BuildServiceProvider(); using var scope = provider.CreateScope();
            //Acct
            Func<Task> action = () => scope.ServiceProvider.GetRequiredService<IMediator>().Send(request);

            //Assert
            await Assert.ThrowsAnyAsync<ArgumentException>(action);
        }
    }
}
