using System.Globalization;
using Shop.Application.Customers.Wallets.RequestDeposit;
using Shop.Application.Customers.Wishlists;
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
            var price = decimal.Parse(input, CultureInfo.InvariantCulture);
            Assert.Equal(valid, Record.Exception(() => DomainGuard.Amount(price, "Price")) == null);
            var results = new[]
            {
                new AddInventorySellerCommandValidator().Validate(new AddInventorySellerCommand(1, 2, price, 0, null, BookCondition.New, "New", null)),
                new EditInventorySellerCommandValidator().Validate(new EditInventorySellerCommand(1, 2, price, 0, null, BookCondition.New, "New", null)),
                new AddWishlistItemCommandInputValidator().Validate(new AddWishlistItemCommand(1, 2, null, price, null)),
                new ChargeWalletUserCommandValidator().Validate(new ChargeWalletUserCommand(1, price, "Deposit", false, WalletType.Deposit))
            };
            Assert.All(results, result => Assert.Equal(valid, result.IsValid));
        }
    }
}
