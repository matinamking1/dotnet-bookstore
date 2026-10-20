using Common.Application.Files;
using Common.Application.Security;
using Microsoft.Extensions.DependencyInjection;
using Shop.Domain.Sales.Orders.Policies;
using Shop.Domain.Sales.Orders.ValueObject;
using Shop.Infrastructure;
using Shop.Infrastructure.Files;
using Shop.Infrastructure.Persistent.Dapper;
using Test.Infrastructure.Support;

namespace Test.Infrastructure.DependencyInjection
{
    public class ConfigurationBoundaryTests
    {
        private static CheckoutPolicy Policy() => new(new ShippingMethod("Post", 100), TimeSpan.FromMinutes(15));
        private const string ConnectionString = "Server=(localdb)\\MSSQLLocalDB;Database=ConfigurationOnly;Integrated Security=true";

        [Fact]
        public async Task Explicit_content_root_controls_actual_storage_and_singletons_are_shared_across_scopes()
        {
            using var temporary = new TemporaryDirectory();
            var services = new ServiceCollection();
            var options = LocalFileStorageOptions.ForWebRoot(temporary.Path);
            InfrastructureBootstrapper.Init(services, ConnectionString, Policy(), options);
            await using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
            using var first = provider.CreateScope(); using var second = provider.CreateScope();
            Assert.Same(options, first.ServiceProvider.GetRequiredService<LocalFileStorageOptions>());
            Assert.Same(first.ServiceProvider.GetRequiredService<IPasswordHasher>(), second.ServiceProvider.GetRequiredService<IPasswordHasher>());
            Assert.Same(first.ServiceProvider.GetRequiredService<IFileContentValidator>(), second.ServiceProvider.GetRequiredService<IFileContentValidator>());
            Assert.Same(first.ServiceProvider.GetRequiredService<TimeProvider>(), second.ServiceProvider.GetRequiredService<TimeProvider>());
            Assert.Same(first.ServiceProvider.GetRequiredService<CheckoutPolicy>(), second.ServiceProvider.GetRequiredService<CheckoutPolicy>());
            var storage = first.ServiceProvider.GetRequiredService<IFileStorage>();
            foreach (var area in options.StorageAreas)
            {
                var name = await storage.SaveAsync(new Upload(), area.Key);
                var path = Path.Combine(temporary.Path, area.Value, name);
                Assert.Equal(new byte[] { 1 }, await File.ReadAllBytesAsync(path));
                await storage.DeleteAsync(area.Key, name);
                Assert.False(File.Exists(path));
            }
            Assert.Throws<InvalidOperationException>(() => provider.GetRequiredService<IFileStorage>());
            Assert.Throws<NotSupportedException>(() => ((IDictionary<string, string>)options.StorageAreas).Add("unsafe", "outside"));
        }

        [Fact]
        public void Null_and_invalid_registration_arguments_are_rejected_before_mutating_services()
        {
            using var temporary = new TemporaryDirectory();
            var services = new ServiceCollection();
            var options = LocalFileStorageOptions.ForWebRoot(temporary.Path);
            Assert.Throws<ArgumentNullException>(() => InfrastructureBootstrapper.Init(null!, ConnectionString, Policy(), options));
            Assert.Throws<ArgumentNullException>(() => InfrastructureBootstrapper.Init(services, ConnectionString, null!, options));
            Assert.Throws<ArgumentNullException>(() => InfrastructureBootstrapper.Init(services, ConnectionString, Policy(), null!));
            Assert.Throws<ArgumentException>(() => InfrastructureBootstrapper.Init(services, " ", Policy(), options));
            Assert.Empty(services);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public void Dapper_connection_factory_rejects_a_missing_connection_string(string? value) =>
            Assert.ThrowsAny<ArgumentException>(() => new DapperContext(value!));

        private sealed class Upload : IUploadedFile
        {
            public string FileName => "image.png";
            public long Length => 1;
            public Stream OpenReadStream() => new MemoryStream(new byte[] { 1 });
        }
    }
}
