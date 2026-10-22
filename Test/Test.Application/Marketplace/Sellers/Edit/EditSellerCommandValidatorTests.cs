using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Marketplace.Sellers.Edit;
using Shop.Domain.Marketplace.Sellers.Enums;
using Test.Application.Marketplace.Sellers.Support;

namespace Test.Application.Marketplace.Sellers.Edit
{
    public class EditSellerCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands()
        {
            foreach (var name in new[]
                         { "x", "کتابفروشی", new string('x', 200), "  Bookshop  ", "  " + new string('x', 200) + "  " })
                yield return new object[] { new SellerCommandInput { ShopName = name }.Edit() };
            yield return new object[] { new SellerCommandInput { NationalCode = "1234567891" }.Edit() };
            foreach (var value in Enum.GetValues<SellerStatus>())
                yield return new object[] { new SellerCommandInput { Status = value }.Edit() };
            yield return new object[] { new SellerCommandInput { SellerId = long.MaxValue }.Edit() };
        }

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var name in new[]
                         { null, "", "  ", "\t\r\n", new string('x', 201), " " + new string('x', 201) + " " })
                yield return new object[] { new SellerCommandInput { ShopName = name! }.Edit(), "ShopName" };
            foreach (var code in new[]
                     {
                         null, "", " ", "123456789", "12345678901", "1234567890", "1111111111", "0000000000",
                         "abcdefghij", "۱۲۳۴۵۶۷۸۹۱", " 1234567891", "1234567891 "
                     })
                yield return new object[] { new SellerCommandInput { NationalCode = code! }.Edit(), "NationalCode" };
            foreach (var id in new[] { 0L, -1L, long.MinValue })
            {
                yield return new object[] { new SellerCommandInput { UserId = id }.Edit(), "UserId" };
                yield return new object[] { new SellerCommandInput { SellerId = id }.Edit(), "SellerId" };
            }

            foreach (var value in new[] { (SellerStatus)(-1), (SellerStatus)int.MaxValue })
                yield return new object[] { new SellerCommandInput { Status = value }.Edit(), "SellerStatus" };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public void Validate_WhenValid_AcceptsWithoutMutatingCommand(EditSellerCommand command)
        {
            //Arrange
            var original = command with { };

            //Acct
            var result = new EditSellerCommandValidator().TestValidate(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            command.Should().Be(original);
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public void Validate_WhenInvalid_ReportsProperty(EditSellerCommand command, string property)
        {
            //Arrange
            var validator = new EditSellerCommandValidator();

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
                { UserId = 0, SellerId = 0, ShopName = "", NationalCode = "", Status = (SellerStatus)(-1) }.Edit();

            //Acct
            var result = new EditSellerCommandValidator().Validate(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Should().Contain(new[]
                { "UserId", "SellerId", "ShopName", "NationalCode", "SellerStatus" });
        }
    }
}