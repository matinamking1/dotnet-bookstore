using Shop.Query.Catalog.Categories.Children.Index;
using Shop.Query.Catalog.Categories.Show;
using Shop.Query.Content.Banners.Index;
using Shop.Query.Content.Banners.Show;
using Shop.Query.Content.Sliders.Show;
using Shop.Query.Geography.Cities.Index;
using Shop.Query.Geography.Cities.Show;
using Shop.Query.Geography.States.Show;
using Shop.Query.Identity.Roles.Show;
using Shop.Query.Sales.Orders.Index;
using Shop.Query.Sales.Orders.Index.Filters;
using Shop.Query.Sales.Orders.Show;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.Sales.Orders;
using Test.Query.Support;

namespace Test.Query.Integration
{
    public class PagingAndLookupTests : IClassFixture<SqlTestDatabase>
    {
        private readonly SqlTestDatabase _database;
        public PagingAndLookupTests(SqlTestDatabase database) => _database = database;
        public static IEnumerable<object[]> Pages() => QueryCases.All().Where(x => x.Value().GetType().GetProperty("Page") != null ||
            x.Value().GetType().GetProperty("FilterParams") != null).Select(x => new object[] { x.Key });

        [SqlServerTheory]
        [MemberData(nameof(Pages))]
        public async Task Every_paged_query_returns_empty_items_beyond_the_last_page_without_losing_total_count(string name)
        {
            //Arrange
            await using var session = await _database.OpenSession();
            var request = QueryCases.All(_database)[name]();
            if (request.GetType().GetProperty("Page") is { } page) page.SetValue(request, 100);
            else if (request.GetType().GetProperty("FilterParams")?.GetValue(request) is global::Common.Query.Pagination.PaginationParameters filter) filter.PageId = 100;
            //Acct
            var result = await session.Get<IMediator>().Send(request);

            //Assert
            Assert.NotNull(result);
            var type = result.GetType();
            var collection = result as System.Collections.IEnumerable ?? (System.Collections.IEnumerable?)(
                type.GetProperty("Items")?.GetValue(result) ?? type.GetProperty("Data")?.GetValue(result) ?? type.GetProperty("Entries")?.GetValue(result));
            Assert.NotNull(collection); Assert.Empty(collection.Cast<object>());
            var count = type.GetProperty("TotalCount")?.GetValue(result) ?? type.GetProperty("EntityCount")?.GetValue(result);
            if (count != null) Assert.True(Convert.ToInt32(count) > 0);
            Assert.Empty(session.Context.ChangeTracker.Entries());
        }

        [SqlServerTheory]
        [InlineData("book")]
        [InlineData("edition")]
        [InlineData("listing")]
        [InlineData("seller")]
        [InlineData("seller-profile")]
        [InlineData("category")]
        [InlineData("review")]
        [InlineData("order")]
        [InlineData("user")]
        [InlineData("role")]
        [InlineData("state")]
        [InlineData("city")]
        [InlineData("banner")]
        [InlineData("slider")]
        public async Task Every_detail_query_models_not_found_as_null(string name)
        {
            //Arrange
            await using var session = await _database.OpenSession();
            var request = QueryCases.All(_database)[name]();
            var property = request.GetType().GetProperties().First(x => x.PropertyType == typeof(long));
            property.SetValue(request, long.MaxValue);
            //Acct
            var actual = await session.Get<IMediator>().Send(request);

            //Assert
            Assert.Null(actual);
        }

        [SqlServerFact]
        public async Task Category_hierarchy_geography_content_and_role_permissions_map_their_actual_fields()
        {
            //Arrange
            await using var session = await _database.OpenSession(); var mediator = session.Get<IMediator>();
            //Acct
            var category = await mediator.Send(new GetCategoryByIdQuery { CategoryId = _database.CategoryId });

            //Assert
            Assert.NotNull(category);
            Assert.Equal("Root", category.Title); Assert.Equal("seed-root", category.Slug);
            Assert.Equal("Leaf", Assert.Single(Assert.Single(category.ChildCategory).SecondaryChildCategory).Title);
            Assert.Empty(await mediator.Send(new GetChildCategoriesQuery { ParentId = long.MaxValue }));
            var role = await mediator.Send(new GetRoleByIdQuery(_database.RoleId)); Assert.NotNull(role);
            Assert.Equal(Shop.Domain.Identity.Roles.Enums.Permission.ManageCatalog, Assert.Single(role.Permissions));
            var city = await mediator.Send(new GetCityByIdQuery(_database.CityId)); Assert.NotNull(city); Assert.Equal(_database.StateId, city.StateId);
            Assert.Empty((await mediator.Send(new GetCitiesQuery(long.MaxValue))).Items);
            Assert.Equal("Seed state", (await mediator.Send(new GetStateByIdQuery(_database.StateId)))?.Name);
            Assert.Equal("/books", (await mediator.Send(new GetBannerByIdQuery(_database.BannerId)))?.Link);
            Assert.Equal("Slider", (await mediator.Send(new GetSliderByIdQuery(_database.SliderId)))?.Title);
            Assert.Empty((await mediator.Send(new GetBannersQuery(Position: (Shop.Domain.Content.Enums.BannerPosition)1))).Items);
        }

        [SqlServerFact]
        public async Task Empty_cart_has_zero_totals_and_nullable_profile_does_not_break_order_filters()
        {
            //Arrange
            await using var session = await _database.OpenSession();
            var cart = new Order(_database.SecondUserId); session.Context.Add(cart); await session.Context.SaveChangesAsync(); session.Context.ChangeTracker.Clear();
            var mediator = session.Get<IMediator>();
            //Acct
            var result = await mediator.Send(new GetOrdersQuery(new OrderFilterParam { UserId = _database.SecondUserId }));
            //Assert
            var row = Assert.Single(result.Data); Assert.Equal(0, row.TotalPrice); Assert.Equal(0, row.TotalItemCount);
            Assert.Null(row.City); Assert.Null(row.State); Assert.Null(row.ShipingType);
            var detail = await mediator.Send(new GetOrderByIdQuery(cart.Id, _database.SecondUserId)); Assert.NotNull(detail);
            Assert.Equal(0, detail.TotalPrice); Assert.Empty(detail.OrderItems);
        }
    }
}
