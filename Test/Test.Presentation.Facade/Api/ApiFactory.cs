using System.Net;
using Common.Application;
using Common.Application.Security;
using Common.Query.Pagination;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;
using Shop.Presentation.Facade.Catalog.Authors;
using Shop.Presentation.Facade.Catalog.Authors.Requests;
using Shop.Query.Catalog.Authors.Index.DTOs;

namespace Test.Presentation.Facade.Api
{
    public sealed class ApiFactory : WebApplicationFactory<global::Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            using var signingKey = System.Security.Cryptography.RSA.Create(2048);
            builder.UseSetting("Jwt:Issuer", "https://issuer.example.test");
            builder.UseSetting("Jwt:Audience", "shop-test");
            builder.UseSetting("Jwt:PrivateKeyPem", signingKey.ExportRSAPrivateKeyPem());
            builder.UseSetting("ConnectionStrings:DefaultConnection", "Server=MustNotConnect;Database=MustNotConnect;Integrated Security=true");
            builder.UseSetting("Checkout:PerSellerShippingCost", "100");
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IAccessSessionService>();
                services.AddScoped<IAccessSessionService, FakeSessions>();
                services.RemoveAll<IAuthorFacade>();
                var authors = Substitute.For<IAuthorFacade>();
                authors.GetAuthorsAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<string?>(), Arg.Any<CancellationToken>())
                    .Returns(new PagedResult<AuthorSummaryDto>(0, Array.Empty<AuthorSummaryDto>()));
                authors.CreateAuthorAsync(Arg.Any<CreateAuthorRequest>(), Arg.Any<CancellationToken>())
                    .Returns(OperationResult<long>.Success(42));
                services.AddSingleton(authors);
            });
        }
        public HttpClient Client(string? token = null)
        {
            var client = CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost"), AllowAutoRedirect = false });
            if (token != null) client.DefaultRequestHeaders.Authorization = new("Bearer", token);
            return client;
        }

        private sealed class FakeSessions : IAccessSessionService
        {
            public Task<AuthenticatedAccount?> AuthenticateAsync(string token, CancellationToken cancellationToken)
            {
                var permission = token switch { "catalog" => 1, "orders" => 2, "users" => 4, "roles" => 5, _ => 0 };
                AuthenticatedAccount? result = token == "invalid" ? null : new(7, token == "seller" ? 9 : null,
                    Guid.Parse("11111111-1111-1111-1111-111111111111"), permission == 0 ? Array.Empty<int>() : new[] { permission });
                return Task.FromResult(result);
            }
            public Task<AccessTokens?> LoginAsync(string email, string password, CancellationToken cancellationToken) => Task.FromResult<AccessTokens?>(null);
            public Task<AccessTokens?> RefreshAsync(string refreshToken, CancellationToken cancellationToken) => Task.FromResult<AccessTokens?>(null);
            public Task RevokeAsync(long userId, Guid? sessionId, CancellationToken cancellationToken) => Task.CompletedTask;
            public Task<bool> ChangePasswordAsync(long userId, string currentPassword, string newPassword, CancellationToken cancellationToken) => Task.FromResult(false);
            public Task CleanupAsync(CancellationToken cancellationToken) => Task.CompletedTask;
        }
    }
}
