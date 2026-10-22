using Common.Domain;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Shop.Application;
using Shop.Application.Customers.Wallets.RequestDeposit;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Customers.Users.Services;
using Shop.Domain.Customers.Wallets;
using Shop.Domain.Customers.Wallets.Repository;

namespace Test.Application.Customers.Wallets.Support
{
    internal sealed class WalletCommandTestContext
    {
        public IUserRepository Users { get; } = Substitute.For<IUserRepository>();
        public IWalletAccountRepository Wallets { get; } = Substitute.For<IWalletAccountRepository>();

        public WalletCommandTestContext()
        {
            var user = User.Register("wallet@example.test", "test-hash", Substitute.For<IUserDomainService>());
            Users.GetAsync(42, Arg.Any<CancellationToken>()).Returns(user);
        }

        public RequestWalletDepositCommandHandler Handler() => new(Wallets, Users);

        public WalletAccount ExistingAccount()
        {
            var account = new WalletAccount(42);
            var identity = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))
                           ?? throw new InvalidOperationException("Identity is missing.");
            identity.SetValue(account, 84L);
            var transaction = account.RequestDeposit(20000m, "Existing deposit");
            account.ConfirmDeposit(transaction, "existing-reference", new DateTime(2026, 1, 1));
            Wallets.GetByUser(42, Arg.Any<CancellationToken>()).Returns(account);
            return account;
        }

        public ServiceProvider Provider()
        {
            var services = new ServiceCollection();
            services.AddSingleton(Users);
            services.AddSingleton(Wallets);
            services.AddSingleton<ILoggerFactory>(NullLoggerFactory.Instance);
            ApplicationBootstrapper.Init(services);
            return services.BuildServiceProvider();
        }
    }
}