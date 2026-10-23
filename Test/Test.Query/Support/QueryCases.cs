using Shop.Query.Catalog.Categories.Children.Index;
using Shop.Query.Catalog.Categories.Index;
using Shop.Query.Catalog.Categories.Show;
using Shop.Query.Catalog.Editions.Index;
using Shop.Query.Catalog.Editions.Show;
using Shop.Query.Catalog.Reviews.Index;
using Shop.Query.Catalog.Reviews.Index.Filters;
using Shop.Query.Catalog.Reviews.Show;
using Shop.Query.Content.Banners.Index;
using Shop.Query.Content.Banners.Show;
using Shop.Query.Content.Sliders.Index;
using Shop.Query.Content.Sliders.Show;
using Shop.Query.Customers.Users.Index;
using Shop.Query.Customers.Users.Show;
using Shop.Query.Customers.Wallets.Show;
using Shop.Query.Customers.Wishlists.Index;
using Shop.Query.Customers.Wishlists.Matches.Index;
using Shop.Query.Geography.Cities.Index;
using Shop.Query.Geography.Cities.Show;
using Shop.Query.Geography.States.Index;
using Shop.Query.Geography.States.Show;
using Shop.Query.Identity.Roles.Index;
using Shop.Query.Identity.Roles.Show;
using Shop.Query.Marketplace.Listings.Books.Index;
using Shop.Query.Marketplace.Listings.Sellers.Index;
using Shop.Query.Marketplace.Listings.Show;
using Shop.Query.Marketplace.Sellers.Index;
using Shop.Query.Marketplace.Sellers.Profile.Show;
using Shop.Query.Marketplace.Sellers.Show;
using Shop.Query.Sales.Orders.Index;
using Shop.Query.Sales.Orders.Index.Filters;
using Shop.Query.Sales.Orders.Show;
using Shop.Query.Catalog.Books.Index.Search;
using Shop.Query.Catalog.Authors.Books.Index;
using Shop.Query.Catalog.Authors.Index;
using Shop.Query.Catalog.Authors.Show;
using Shop.Query.Catalog.Authors;
using Common.Query;
using MediatR;
using Shop.Query.Catalog;
using Shop.Query.Catalog.Books;
using Shop.Query.Catalog.Books.Index;
using Shop.Query.Catalog.Books.Show;

namespace Test.Query.Support
{
    internal static class QueryCases
    {
        public static Dictionary<string, Func<IBaseRequest>> All(SqlTestDatabase? db = null)
        {
            var user = db?.UserId ?? 1; var seller = db?.SellerId ?? 1; var book = db?.BookId ?? 1;
            return new()
            {
                ["authors"] = () => new GetAuthorsQuery(),
                ["author"] = () => new GetAuthorByIdQuery(db?.AuthorId ?? 1),
                ["author-books"] = () => new GetAuthorBooksQuery(db?.AuthorId ?? 1),
                ["search"] = () => new SearchBooksQuery(),
                ["book"] = () => new GetBookByIdQuery(book), ["books"] = () => new GetBooksQuery(),
                ["edition"] = () => new GetBookEditionByIdQuery(db?.EditionId ?? 1), ["editions"] = () => new GetBookEditionsQuery(book),
                ["offers"] = () => new GetBookOffersQuery(book), ["listing"] = () => new GetListingByIdQuery(db?.ListingId ?? 1),
                ["seller-listings"] = () => new GetSellerListingsQuery(seller), ["sellers"] = () => new GetSellersQuery(),
                ["seller"] = () => new GetSellerByIdQuery(seller), ["seller-profile"] = () => new GetSellerProfileQuery(seller),
                ["categories"] = () => new GetCategoriesQuery(), ["category"] = () => new GetCategoryByIdQuery { CategoryId = db?.CategoryId ?? 1 },
                ["category-children"] = () => new GetChildCategoriesQuery { ParentId = db?.CategoryId ?? 1 },
                ["review"] = () => new GetCommentByIdQuery { CommentId = db?.CommentId ?? 1 },
                ["reviews"] = () => new GetCommentsQuery(new CommentFilterParam()),
                ["orders"] = () => new GetOrdersQuery(new OrderFilterParam()),
                ["order"] = () => new GetOrderByIdQuery(db?.PaidOrderId ?? 1, user),
                ["user"] = () => new GetUserProfileQuery(user), ["users"] = () => new GetUsersQuery(),
                ["wallet"] = () => new GetWalletQuery(user), ["wishlist"] = () => new GetWishlistQuery(user),
                ["matches"] = () => new GetWishlistMatchesQuery(user),
                ["roles"] = () => new GetRolesQuery(), ["role"] = () => new GetRoleByIdQuery(db?.RoleId ?? 1),
                ["states"] = () => new GetStatesQuery(), ["state"] = () => new GetStateByIdQuery(db?.StateId ?? 1),
                ["cities"] = () => new GetCitiesQuery(db?.StateId ?? 1), ["city"] = () => new GetCityByIdQuery(db?.CityId ?? 1),
                ["banners"] = () => new GetBannersQuery(), ["banner"] = () => new GetBannerByIdQuery(db?.BannerId ?? 1),
                ["sliders"] = () => new GetSlidersQuery(), ["slider"] = () => new GetSliderByIdQuery(db?.SliderId ?? 1)
            };
        }
        public static IEnumerable<object[]> Names() => All().Keys.Select(x => new object[] { x });
    }
}
