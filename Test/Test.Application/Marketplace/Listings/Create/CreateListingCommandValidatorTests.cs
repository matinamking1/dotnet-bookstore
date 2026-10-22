using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Marketplace.Listings.Create;
using Shop.Domain.Marketplace.Listings.Enums;
using Test.Application.Marketplace.Listings.Support;

namespace Test.Application.Marketplace.Listings.Create
{
    public class CreateListingCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands()
        {
            yield return new object[] { new ListingCommandInput().Create() };
            foreach (var price in new[] { 0.01m, 1m, 100.000m, 100.0100m, 9999999999999999.99m })
                yield return new object[] { new ListingCommandInput { Price = price }.Create() };
            foreach (var count in new[] { 0, int.MaxValue })
                yield return new object[] { new ListingCommandInput { Count = count }.Create() };
            foreach (var discount in new[] { 0, 99 })
                yield return new object[] { new ListingCommandInput { Discount = discount }.Create() };
            foreach (var condition in Enum.GetValues<BookCondition>())
                yield return new object[]
                    { new ListingCommandInput { Condition = condition, Image = "  actual.jpg  " }.Create() };
            yield return new object[]
            {
                new ListingCommandInput
                    {
                        Description = "  " + new string('x', 2000) + "  ", Image = "  " + new string('x', 120) + "  "
                    }
                    .Create()
            };
            yield return new object[]
                { new ListingCommandInput { Description = "سالم", Price = 0.50m, Discount = 99 }.Create() };
        }

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var id in new[] { 0L, -1L, long.MinValue })
            {
                yield return new object[] { new ListingCommandInput { SellerId = id }.Create(), "SellerId" };
                yield return new object[] { new ListingCommandInput { BookEditionId = id }.Create(), "BookEditionId" };
            }

            foreach (var price in new[]
                         { 0m, -1m, 0.001m, 100.001m, 10000000000000000m, decimal.MinValue, decimal.MaxValue })
                yield return new object[] { new ListingCommandInput { Price = price }.Create(), "Price" };
            yield return new object[] { new ListingCommandInput { Price = 0.49m, Discount = 99 }.Create(), "Price" };
            foreach (var count in new[] { -1, int.MinValue })
                yield return new object[] { new ListingCommandInput { Count = count }.Create(), "Count" };
            foreach (var discount in new[] { -1, 100, int.MinValue, int.MaxValue })
                yield return new object[]
                    { new ListingCommandInput { Discount = discount }.Create(), "DiscountPercentage" };
            foreach (var condition in new[] { (BookCondition)(-1), (BookCondition)int.MaxValue })
                yield return new object[]
                    { new ListingCommandInput { Condition = condition, Image = "actual.jpg" }.Create(), "Condition" };
            foreach (var description in new[]
                         { null, "", "  ", new string('x', 2001), " " + new string('x', 2001) + " " })
                yield return new object[]
                    { new ListingCommandInput { Description = description! }.Create(), "ConditionDescription" };
            foreach (var image in new[] { "", "  ", new string('x', 121), " " + new string('x', 121) + " " })
                yield return new object[] { new ListingCommandInput { Image = image }.Create(), "ActualImageName" };
            foreach (var condition in Enum.GetValues<BookCondition>()
                         .Where(condition => condition != BookCondition.New))
                yield return new object[]
                    { new ListingCommandInput { Condition = condition }.Create(), "ActualImageName" };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public void Validate_WhenValid_AcceptsWithoutChangingCommand(CreateListingCommand command)
        {
            //Arrange
            var original = command with { };

            //Acct
            var result = new CreateListingCommandValidator().TestValidate(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            command.Should().Be(original);
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public void Validate_WhenInvalid_ReportsProperty(CreateListingCommand command, string property)
        {
            //Arrange
            var validator = new CreateListingCommandValidator();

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
                { SellerId = 0, BookEditionId = 0, Price = 0, Count = -1, Description = "" }.Create();

            //Acct
            var result = new CreateListingCommandValidator().Validate(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Should().Contain(new[]
                { "SellerId", "BookEditionId", "Price", "Count", "ConditionDescription" });
        }
    }
}