using System.Globalization;
using Shop.Application.Customers.Wallets.RequestDeposit;
using Shop.Application.Customers.Wishlists.AddItem;
using Shop.Application.Marketplace.Listings.Create;
using Shop.Application.Marketplace.Listings.Edit;
using Shop.Domain.Customers.Wallets.Enums;
using Shop.Domain.Marketplace.Listings.Enums;
using Shop.Domain.Shared;

namespace Test.Application.Common
{
    public class MoneyValidationTests
    {
        [Theory]
        [InlineData("10000.000", true)]
        [InlineData("10000.001", false)]
        [InlineData("9999999999999999.99", true)]
        [InlineData("10000000000000000", false)]
        public void Monetary_input_validation_matches_domain_precision_without_rejecting_trailing_zeros(string input, bool valid)
        {
            //Arrange
            var price = decimal.Parse(input, CultureInfo.InvariantCulture);
            //Acct
            var domainError = Record.Exception(() => DomainGuard.Amount(price, "Price"));
            var results = new[]
            {
                new CreateListingCommandValidator().Validate(new CreateListingCommand(1, 2, price, 0, null, BookCondition.New, "New", null)),
                new EditListingCommandValidator().Validate(new EditListingCommand(1, 2, price, 0, null, BookCondition.New, "New", null)),
                new AddWishlistItemCommandValidator().Validate(new AddWishlistItemCommand(1, 2, null, price, null)),
                new RequestWalletDepositCommandValidator().Validate(new RequestWalletDepositCommand(1, price, "Deposit", false, WalletType.Deposit))
            };
            //Assert
            Assert.Equal(valid, domainError == null);
            Assert.All(results, result => Assert.Equal(valid, result.IsValid));
        }
    }
}
