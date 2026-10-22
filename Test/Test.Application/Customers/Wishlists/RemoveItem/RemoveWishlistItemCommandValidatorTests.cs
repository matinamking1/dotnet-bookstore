using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Customers.Wishlists.RemoveItem;
using Test.Application.Customers.Wishlists.Support;

namespace Test.Application.Customers.Wishlists.RemoveItem
{
    public class RemoveWishlistItemCommandValidatorTests
    {
        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var id in new[] { 0L, -1L, long.MinValue })
            {
                yield return new object[] { new WishlistCommandInput { UserId = id }.Remove(), "UserId" };
                yield return new object[] { new WishlistCommandInput { ItemId = id }.Remove(), "ItemId" };
            }
        }

        [Theory]
        [InlineData(1, 1)]
        [InlineData(42, 7)]
        [InlineData(long.MaxValue, long.MaxValue)]
        public void Validate_WhenPositive_AcceptsWithoutChangingInput(long userId, long itemId)
        {
            //Arrange
            var command = new RemoveWishlistItemCommand(userId, itemId);
            var original = command with { };
            //Acct
            var result = new RemoveWishlistItemCommandValidator().TestValidate(command);
            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            command.Should().Be(original);
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public void Validate_WhenInvalid_ReportsProperty(RemoveWishlistItemCommand command, string property)
        {
            //Arrange
            var validator = new RemoveWishlistItemCommandValidator();
            //Acct
            var result = validator.TestValidate(command);
            //Assert
            result.ShouldHaveValidationErrorFor(property);
        }

        [Fact]
        public void Validate_WhenBothIdentifiersInvalid_ReportsBoth()
        {
            //Arrange
            var command = new RemoveWishlistItemCommand(0, 0);
            //Acct
            var result = new RemoveWishlistItemCommandValidator().Validate(command);
            //Assert
            result.Errors.Select(error => error.PropertyName).Should().Contain(new[] { "UserId", "ItemId" });
        }
    }
}