using System.Net;
using System.Net.Http.Json;
using Common.Application.Security;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;

namespace Test.Presentation.Facade.Api
{
    public sealed class JwtBearerFlowTests
    {
        [Theory]
        [InlineData(false, 201)]
        [InlineData(true, 401)]
        public async Task Bearer_WhenJwtIsSignedOrTampered_UsesRealSignatureValidation(bool tampered, int expected)
        {
            //Arrange
            await using var root = new ApiFactory();
            await using var factory = root.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IAccessSessionService>();
                services.AddScoped(provider =>
                {
                    var sessions = Substitute.For<IAccessSessionService>();
                    var tokens = provider.GetRequiredService<IAccessTokenService>();
                    sessions.AuthenticateAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(async call =>
                    {
                        var identity = await tokens.ValidateAsync(call.ArgAt<string>(0), call.ArgAt<CancellationToken>(1));
                        return identity == null ? null : new AuthenticatedAccount(identity.UserId, null, identity.SessionId, new[] { 1 });
                    });
                    return sessions;
                });
            }));
            var token = factory.Services.GetRequiredService<IAccessTokenService>()
                .Create(7, Guid.NewGuid(), DateTime.UtcNow.AddMinutes(15));
            if (tampered)
            {
                var parts = token.Split('.');
                parts[1] = parts[1][..^1] + (parts[1][^1] == 'A' ? "B" : "A");
                token = string.Join('.', parts);
            }
            using var client = factory.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
            client.DefaultRequestHeaders.Authorization = new("Bearer", token);

            //Acct
            var response = await client.PostAsJsonAsync("/api/v1/authors", new { Name = "Author", Slug = "author", Biography = "Biography" });

            //Assert
            Assert.Equal(expected, (int)response.StatusCode);
        }
    }
}
