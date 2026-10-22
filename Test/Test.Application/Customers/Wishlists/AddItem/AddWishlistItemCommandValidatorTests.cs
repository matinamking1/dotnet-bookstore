using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Customers.Wishlists.AddItem;
using Shop.Domain.Marketplace.Listings.Enums;
using Test.Application.Customers.Wishlists.Support;

namespace Test.Application.Customers.Wishlists.AddItem
{
    public class AddWishlistItemCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands()
        {
            yield return new object[] { new WishlistCommandInput().Add() };
            yield return new object[] { new WishlistCommandInput { BookEditionId = 20 }.Add() };
            foreach (var price in new[] { 0.01m, 1m, 100.000m, 100.0100m, 9999999999999999.99m })
                yield return new object[] { new WishlistCommandInput { MaximumPrice = price }.Add() };
            foreach (var condition in Enum.GetValues<BookCondition>())
                yield return new object[]
                {
                    new WishlistCommandInput { BookEditionId = 20, MaximumPrice = 100m, Condition = condition }.Add()
                };
        }

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var id in new[] { 0L, -1L, long.MinValue })
            {
                yield return new object[] { new WishlistCommandInput { UserId = id }.Add(), "UserId" };
                yield return new object[] { new WishlistCommandInput { BookId = id }.Add(), "BookId" };
                yield return new object[] { new WishlistCommandInput { BookEditionId = id }.Add(), "BookEditionId" };
            }

            foreach (var price in new[]
                         { 0m, -1m, 0.001m, 100.001m, 10000000000000000m, decimal.MinValue, decimal.MaxValue })
                yield return new object[] { new WishlistCommandInput { MaximumPrice = price }.Add(), "MaximumPrice" };
            foreach (var condition in new[] { (BookCondition)(-1), (BookCondition)int.MaxValue })
                yield return new object[]
                    { new WishlistCommandInput { Condition = condition }.Add(), "WorstAcceptableCondition" };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public void Validate_WhenValid_AcceptsWithoutChangingInput(AddWishlistItemCommand command)
        {
            //Arrange
            var original = command with { };
            //Acct
            var result = new AddWishlistItemCommandValidator().TestValidate(command);
            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            command.Should().Be(original);
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public void Validate_WhenInvalid_ReportsProperty(AddWishlistItemCommand command, string property)
        {
            //Arrange
            var validator = new AddWishlistItemCommandValidator();
            //Acct
            var result = validator.TestValidate(command);
            //Assert
            result.ShouldHaveValidationErrorFor(property);
        }

        [Fact]
        public void Validate_WhenSeveralFieldsInvalid_ReportsAllFields()
        {
            //Arrange
            var command = new WishlistCommandInput
                { UserId = 0, BookId = 0, BookEditionId = 0, MaximumPrice = 0, Condition = (BookCondition)(-1) }.Add();
            //Acct
            var result = new AddWishlistItemCommandValidator().Validate(command);
            //Assert
            result.Errors.Select(error => error.PropertyName).Should().Contain(new[]
                { "UserId", "BookId", "BookEditionId", "MaximumPrice", "WorstAcceptableCondition" });
        }

        [Fact]
        public void Validate_WhenIdentifiersAreLargestPositiveValue_Accepts()
        {
            //Arrange
            var command = new WishlistCommandInput
                { UserId = long.MaxValue, BookId = long.MaxValue, BookEditionId = long.MaxValue }.Add();
            //Acct
            var result = new AddWishlistItemCommandValidator().TestValidate(command);
            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}