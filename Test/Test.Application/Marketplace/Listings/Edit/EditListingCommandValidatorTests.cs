using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Marketplace.Listings.Edit;
using Shop.Domain.Marketplace.Listings.Enums;
using Test.Application.Marketplace.Listings.Support;

namespace Test.Application.Marketplace.Listings.Edit
{
    public class EditListingCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands()
        {
            yield return new object[] { new ListingCommandInput().Edit() };
            foreach (var price in new[] { 0.01m, 1m, 100.000m, 100.0100m, 9999999999999999.99m })
                yield return new object[] { new ListingCommandInput { Price = price }.Edit() };
            foreach (var count in new[] { 0, int.MaxValue })
                yield return new object[] { new ListingCommandInput { Count = count }.Edit() };
            foreach (var discount in new[] { 0, 99 })
                yield return new object[] { new ListingCommandInput { Discount = discount }.Edit() };
            foreach (var condition in Enum.GetValues<BookCondition>())
                yield return new object[]
                    { new ListingCommandInput { Condition = condition, Image = "  actual.jpg  " }.Edit() };
            yield return new object[]
            {
                new ListingCommandInput
                    {
                        Description = "  " + new string('x', 2000) + "  ", Image = "  " + new string('x', 120) + "  "
                    }
                    .Edit()
            };
            yield return new object[]
                { new ListingCommandInput { Description = "سالم", Price = 0.50m, Discount = 99 }.Edit() };
        }

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var id in new[] { 0L, -1L, long.MinValue })
            {
                yield return new object[] { new ListingCommandInput { SellerId = id }.Edit(), "SellerId" };
                yield return new object[] { new ListingCommandInput { ListingId = id }.Edit(), "ListingId" };
            }

            foreach (var price in new[]
                         { 0m, -1m, 0.001m, 100.001m, 10000000000000000m, decimal.MinValue, decimal.MaxValue })
                yield return new object[] { new ListingCommandInput { Price = price }.Edit(), "Price" };
            yield return new object[] { new ListingCommandInput { Price = 0.49m, Discount = 99 }.Edit(), "Price" };
            foreach (var count in new[] { -1, int.MinValue })
                yield return new object[] { new ListingCommandInput { Count = count }.Edit(), "Count" };
            foreach (var discount in new[] { -1, 100, int.MinValue, int.MaxValue })
                yield return new object[]
                    { new ListingCommandInput { Discount = discount }.Edit(), "DiscountPercentage" };
            foreach (var condition in new[] { (BookCondition)(-1), (BookCondition)int.MaxValue })
                yield return new object[]
                    { new ListingCommandInput { Condition = condition, Image = "actual.jpg" }.Edit(), "Condition" };
            foreach (var description in new[]
                         { null, "", "  ", new string('x', 2001), " " + new string('x', 2001) + " " })
                yield return new object[]
                    { new ListingCommandInput { Description = description! }.Edit(), "ConditionDescription" };
            foreach (var image in new[] { "", "  ", new string('x', 121), " " + new string('x', 121) + " " })
                yield return new object[] { new ListingCommandInput { Image = image }.Edit(), "ActualImageName" };
            foreach (var condition in Enum.GetValues<BookCondition>()
                         .Where(condition => condition != BookCondition.New))
                yield return new object[]
                    { new ListingCommandInput { Condition = condition }.Edit(), "ActualImageName" };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public void Validate_WhenValid_AcceptsWithoutChangingCommand(EditListingCommand command)
        {
            //Arrange
            var original = command with { };

            //Acct
            var result = new EditListingCommandValidator().TestValidate(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            command.Should().Be(original);
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public void Validate_WhenInvalid_ReportsProperty(EditListingCommand command, string property)
        {
            //Arrange
            var validator = new EditListingCommandValidator();

            //Acct
            var result = validator.TestValidate(command);

            //Assert
            result.ShouldHaveValidationErrorFor(property);
        }

        [Fact]
        public void Validate_WhenMultiplePropertiesInvalid_ReportsAll()
        {
            //Arrange
            var command = new ListingCommandInput
                { SellerId = 0, ListingId = 0, Price = 0, Count = -1, Description = "" }.Edit();

            //Acct
            var result = new EditListingCommandValidator().Validate(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Should().Contain(new[]
                { "SellerId", "ListingId", "Price", "Count", "ConditionDescription" });
        }
    }
}