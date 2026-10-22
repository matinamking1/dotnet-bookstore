using Common.Domain;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Shop.Application;
using Shop.Application.Marketplace.Sellers.Create;
using Shop.Application.Marketplace.Sellers.Edit;
using Shop.Application.Marketplace.Sellers.ChangeStatus;
using Shop.Domain.Marketplace.Sellers;
using Shop.Domain.Marketplace.Sellers.Enums;
using Shop.Domain.Marketplace.Sellers.Repository;
using Shop.Domain.Marketplace.Sellers.Services;

namespace Test.Application.Marketplace.Sellers.Support
{
    internal sealed class SellerCommandTestContext
    {
        public ISellerRepository Sellers { get; } = Substitute.For<ISellerRepository>();
        public ISellerDomainService Domain { get; } = Substitute.For<ISellerDomainService>();
        public SellerCommandTestContext() => Domain.CheckSellerInfo(Arg.Any<Seller>()).Returns(true);
        public CreateSellerCommandHandler CreateHandler() => new(Sellers, Domain);
        public EditSellerCommandHandler EditHandler() => new(Sellers, Domain);
        public ChangeSellerStatusCommandHandler ChangeStatusHandler() => new(Sellers);

        public Seller ExistingSeller(long id = 42, SellerStatus status = SellerStatus.Now)
        {
            var seller = new Seller("1234567891", 7, "Original", Domain);
            var identity = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))
                           ?? throw new InvalidOperationException("Identity is missing.");
            identity.SetValue(seller, id);
            if (status != SellerStatus.Now) seller.ChangeStatus(status);
            Sellers.GetTracking(id, Arg.Any<CancellationToken>()).Returns(seller);
            Domain.ClearReceivedCalls();
            return seller;
        }

        public ServiceProvider Provider()
        {
            var services = new ServiceCollection();
            services.AddSingleton(Sellers);
            services.AddSingleton(Domain);
            services.AddSingleton<ILoggerFactory>(NullLoggerFactory.Instance);
            ApplicationBootstrapper.Init(services);
            return services.BuildServiceProvider();
        }
    }
}