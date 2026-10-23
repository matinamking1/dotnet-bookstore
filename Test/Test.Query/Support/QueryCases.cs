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
using Shop.Query.Catalog.Editions;
using Shop.Query.Categories.GetById;
using Shop.Query.Categories.GetByParentId;
using Shop.Query.Categories.GetList;
using Shop.Query.Comment.GetById;
using Shop.Query.Comment.GetByFilter;
using Shop.Query.Comment.DTOs.Filter;
using Shop.Query.Content.Banners;
using Shop.Query.Content.Sliders;
using Shop.Query.Customers;
using Shop.Query.Customers.Users;
using Shop.Query.Customers.Wallets;
using Shop.Query.Customers.Wishlists;
using Shop.Query.Geography.Cities;
using Shop.Query.Geography.States;
using Shop.Query.Identity.Roles;
using Shop.Query.Marketplace.Listings;
using Shop.Query.Marketplace.Sellers;
using Shop.Query.Orders.GetById;
using Shop.Query.Orders.GetByFilter;
using Shop.Query.Orders.DTOs.Filter;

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
                ["categories"] = () => new GetListCategoryQuery(), ["category"] = () => new GetByIdCategoryQuery { CategoryId = db?.CategoryId ?? 1 },
                ["category-children"] = () => new GetByParentIdCategoryQuery { ParentId = db?.CategoryId ?? 1 },
                ["review"] = () => new GetByIdCommentQuery { CommentId = db?.CommentId ?? 1 },
                ["reviews"] = () => new GetByFilterCommentQuery(new CommentFilterParam()),
                ["orders"] = () => new GetOrderByFilterQuery(new OrderFilterParam()),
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
