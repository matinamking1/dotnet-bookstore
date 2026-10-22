using Common.Application.Files;
using Common.Domain;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Shop.Application;
using Shop.Application.Content.Sliders.Create;
using Shop.Application.Content.Sliders.Edit;
using Shop.Domain.Content;
using Shop.Domain.Content.Repository;

namespace Test.Application.Content.Sliders.Support
{
    internal sealed class SliderCommandTestContext
    {
        public ISliderRepository Sliders { get; } = Substitute.For<ISliderRepository>();
        public IFileStorage Files { get; } = Substitute.For<IFileStorage>();
        public IFileContentValidator Content { get; } = Substitute.For<IFileContentValidator>();
        public IUploadedFile Image { get; } = Substitute.For<IUploadedFile>();

        public SliderCommandTestContext()
        {
            Content.IsImageAsync(Arg.Any<IUploadedFile>(), Arg.Any<CancellationToken>()).Returns(true);
            Files.SaveAsync(Arg.Any<IUploadedFile>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
                .Returns("new.jpg");
        }

        public CreateSliderCommand Create() => new SliderCommandInput().Create(Image);
        public EditSliderCommand Edit(bool withImage = true) => new SliderCommandInput().Edit(withImage ? Image : null);
        public CreateSliderCommandHandler CreateHandler() => new(Sliders, Files, Content);
        public EditSliderCommandHandler EditHandler() => new(Sliders, Files, Content);

        public Slider ExistingSlider()
        {
            var slider = new Slider("Original title", "/original", "old.jpg");
            var property = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))
                           ?? throw new InvalidOperationException("Entity identity is missing.");
            property.SetValue(slider, 42L);
            Sliders.GetTracking(42, Arg.Any<CancellationToken>()).Returns(slider);
            return slider;
        }

        public ServiceProvider Provider()
        {
            var services = new ServiceCollection();
            services.AddSingleton(Sliders);
            services.AddSingleton(Files);
            services.AddSingleton(Content);
            services.AddSingleton<ILoggerFactory>(NullLoggerFactory.Instance);
            ApplicationBootstrapper.Init(services);
            return services.BuildServiceProvider();
        }
    }
}