using Common.Application;
using Common.Domain;
using NSubstitute;
using Shop.Application.Customers.Wishlists.AddItem;
using Shop.Application.Customers.Wishlists.RemoveItem;
using Shop.Domain.Catalog.Books;
using Shop.Domain.Catalog.Books.Repository;
using Shop.Domain.Catalog.Books.Services;
using Shop.Domain.Catalog.Editions.Repository;
using Shop.Domain.Catalog.Shared;
using Shop.Domain.Catalog.Shared.ValueObject;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Customers.Users.Services;
using Shop.Domain.Customers.Wishlists;
using Shop.Domain.Customers.Wishlists.Repository;
using Shop.Domain.Shared.ValueObject;

namespace Test.Application.Customers
{
    public class WishlistIdentityTests
    {
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Add_returns_generated_long_identity_only_after_save(bool existing)
        {
            //Arrange
            var repository = Substitute.For<IWishlistRepository>();
            var users = Substitute.For<IUserRepository>();
            var books = Substitute.For<IBookRepository>();
            var editions = Substitute.For<IBookEditionRepository>();
            var user = User.Register("user@example.com", "hash", Substitute.For<IUserDomainService>());
            users.GetAsync(1).Returns(user);
            var service = Substitute.For<IBookDomainService>();
            service.CategoryHierarchyIsValid(1, 2, 3).Returns(true);
            var book = new Book(service, "Book", "cover.jpg", "Description", 1, 2, 3,
                new Slug("book"), SeoData.CreateEmpty());
            books.GetAsync(10).Returns(book);
            Wishlist? wishlist = existing ? new Wishlist(1) : null;
            repository.GetByUser(1).Returns(wishlist);
            repository.AddAsync(Arg.Any<Wishlist>()).Returns(call =>
            {
                wishlist = call.Arg<Wishlist>();
                return Task.CompletedTask;
            });
            repository.Save().Returns(_ =>
            {
                Assert.NotNull(wishlist);
                var item = Assert.Single(wishlist.Items);
                Assert.Equal(0L, item.Id);
                var property = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id));
                Assert.NotNull(property);
                property.SetValue(item, 123L);
                return Task.FromResult(1L);
            });

            //Acct
            var result = await new AddWishlistItemCommandHandler(repository, users, books, editions)
                .Handle(new AddWishlistItemCommand(1, 10, null, null, null), default);

            //Assert
            Assert.Equal(OperationResultStatus.Success, result.Status);
            Assert.Equal(123L, result.Data);
            await repository.Received(1).Save();
            await repository.Received(existing ? 0 : 1).AddAsync(Arg.Any<Wishlist>());
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Remove_validator_rejects_nonpositive_long_identity(long id)
        {
            //Arrange
            var validator = new RemoveWishlistItemCommandValidator();

            //Acct
            var result = validator.Validate(new RemoveWishlistItemCommand(1, id));

            //Assert
            Assert.False(result.IsValid);
        }
    }
}
