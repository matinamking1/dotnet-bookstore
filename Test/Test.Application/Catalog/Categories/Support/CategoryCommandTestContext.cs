using Common.Domain;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Shop.Application;
using Shop.Application.Catalog.Categories.Create;
using Shop.Application.Catalog.Categories.Edit;
using Shop.Application.Catalog.Categories.CreateChild;
using Shop.Domain.Catalog.Categories;
using Shop.Domain.Catalog.Categories.Repository;
using Shop.Domain.Catalog.Categories.Services;
using Shop.Domain.Shared.ValueObject;

namespace Test.Application.Catalog.Categories.Support
{
    internal sealed class CategoryCommandTestContext
    {
        public ICategoryRepository Categories { get; } = Substitute.For<ICategoryRepository>();
        public ICategoryDomainService Domain { get; } = Substitute.For<ICategoryDomainService>();
        public CreateCategoryCommandHandler CreateHandler() => new(Categories, Domain);
        public EditCategoryCommandHandler EditHandler() => new(Categories, Domain);
        public CreateChildCategoryCommandHandler CreateChildHandler() => new(Categories, Domain);
        public CreateCategoryCommand Create() => new CategoryCommandInput().Create();
        public EditCategoryCommand Edit() => new CategoryCommandInput().Edit();
        public CreateChildCategoryCommand CreateChild() => new CategoryCommandInput().CreateChild();

        public Category ExistingCategory(bool withChild = false)
        {
            var category = new Category("Original", new Slug("original"), CategoryCommandInput.ValidSeo(), Domain);
            SetId(category, 42);
            if (withChild)
            {
                category.AddChild("Existing child", new Slug("existing-child"), CategoryCommandInput.ValidSeo(),
                    Domain);
                SetId(category.Children[0], 7);
            }

            Categories.GetTracking(42, Arg.Any<CancellationToken>()).Returns(category);
            Domain.ClearReceivedCalls();
            return category;
        }

        public ServiceProvider Provider()
        {
            var services = new ServiceCollection();
            services.AddSingleton(Categories);
            services.AddSingleton(Domain);
            services.AddSingleton<ILoggerFactory>(NullLoggerFactory.Instance);
            ApplicationBootstrapper.Init(services);
            return services.BuildServiceProvider();
        }

        public static void SetId(BaseEntity entity, long id)
        {
            var property = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))
                           ?? throw new InvalidOperationException("Entity identity is missing.");
            property.SetValue(entity, id);
        }
    }
}