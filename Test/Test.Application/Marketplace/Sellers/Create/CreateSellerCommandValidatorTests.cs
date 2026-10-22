using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Marketplace.Sellers.Create;
using Shop.Domain.Marketplace.Sellers.Enums;
using Test.Application.Marketplace.Sellers.Support;

namespace Test.Application.Marketplace.Sellers.Create
{
    public class CreateSellerCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands()
        {
            foreach (var name in new[]
                         { "x", "کتابفروشی", new string('x', 200), "  Bookshop  ", "  " + new string('x', 200) + "  " })
                yield return new object[] { new SellerCommandInput { ShopName = name }.Create() };
            yield return new object[] { new SellerCommandInput { NationalCode = "1234567891" }.Create() };
            yield return new object[] { new SellerCommandInput { UserId = long.MaxValue }.Create() };
        }

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var name in new[]
                         { null, "", "  ", "\t\r\n", new string('x', 201), " " + new string('x', 201) + " " })
                yield return new object[] { new SellerCommandInput { ShopName = name! }.Create(), "ShopName" };
            foreach (var code in new[]
                     {
                         null, "", " ", "123456789", "12345678901", "1234567890", "1111111111", "0000000000",
                         "abcdefghij", "۱۲۳۴۵۶۷۸۹۱", " 1234567891", "1234567891 "
                     })
                yield return new object[] { new SellerCommandInput { NationalCode = code! }.Create(), "NationalCode" };
            foreach (var id in new[] { 0L, -1L, long.MinValue })
            {
                yield return new object[] { new SellerCommandInput { UserId = id }.Create(), "UserId" };
            }
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public void Validate_WhenValid_AcceptsWithoutMutatingCommand(CreateSellerCommand command)
        {
            //Arrange
            var original = command with { };

            //Acct
            var result = new CreateSellerCommandValidator().TestValidate(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            command.Should().Be(original);
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public void Validate_WhenInvalid_ReportsProperty(CreateSellerCommand command, string property)
        {
            //Arrange
            var validator = new CreateSellerCommandValidator();

            //Acct
            var result = validator.TestValidate(command);

            //Assert
            result.ShouldHaveValidationErrorFor(property);
        }

        [Fact]
        public void Validate_WhenMultiplePropertiesInvalid_ReportsAll()
        {
            //Arrange
            var command = new SellerCommandInput
                { UserId = 0, SellerId = 0, ShopName = "", NationalCode = "", Status = (SellerStatus)(-1) }.Create();

            //Acct
            var result = new CreateSellerCommandValidator().Validate(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Should()
                .Contain(new[] { "UserId", "ShopName", "NationalCode" });
        }
    }
}