using Common.Application.Files;
using Common.Domain;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Shop.Application;
using Shop.Application.Content.Banners.Create;
using Shop.Application.Content.Banners.Edit;
using Shop.Domain.Content;
using Shop.Domain.Content.Enums;
using Shop.Domain.Content.Repository;

namespace Test.Application.Content.Banners.Support
{
    internal sealed class BannerCommandTestContext
    {
        public IBannerRepository Banners { get; } = Substitute.For<IBannerRepository>();
        public IFileStorage Files { get; } = Substitute.For<IFileStorage>();
        public IFileContentValidator Content { get; } = Substitute.For<IFileContentValidator>();
        public IUploadedFile Image { get; } = Substitute.For<IUploadedFile>();

        public BannerCommandTestContext()
        {
            Content.IsImageAsync(Arg.Any<IUploadedFile>(), Arg.Any<CancellationToken>()).Returns(true);
            Files.SaveAsync(Arg.Any<IUploadedFile>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
                .Returns("new.jpg");
        }

        public CreateBannerCommand Create() => new BannerCommandInput().Create(Image);
        public EditBannerCommand Edit(bool withImage = true) => new BannerCommandInput().Edit(withImage ? Image : null);
        public CreateBannerCommandHandler CreateHandler() => new(Banners, Files, Content);
        public EditBannerCommandHandler EditHandler() => new(Banners, Files, Content);

        public Banner ExistingBanner()
        {
            var banner = new Banner("/original", "old.jpg", (BannerPosition)0);
            var property = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))
                           ?? throw new InvalidOperationException("Entity identity is missing.");
            property.SetValue(banner, 42L);
            Banners.GetTracking(42, Arg.Any<CancellationToken>()).Returns(banner);
            return banner;
        }

        public ServiceProvider Provider()
        {
            var services = new ServiceCollection();
            services.AddSingleton(Banners);
            services.AddSingleton(Files);
            services.AddSingleton(Content);
            services.AddSingleton<ILoggerFactory>(NullLoggerFactory.Instance);
            ApplicationBootstrapper.Init(services);
            return services.BuildServiceProvider();
        }
    }
}