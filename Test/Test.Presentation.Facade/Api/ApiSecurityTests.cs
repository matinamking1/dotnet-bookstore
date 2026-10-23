using System.Net;
using System.Net.Http.Json;

namespace Test.Presentation.Facade.Api
{
    public sealed class ApiSecurityTests
    {
        [Fact]
        public async Task Get_PublicCatalog_DoesNotRequireAuthentication()
        {
            //Arrange
            await using var factory = new ApiFactory();
            using var client = factory.Client();

            //Acct
            var response = await client.GetAsync("/api/v1/authors");

            //Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("no-store", response.Headers.CacheControl?.ToString());
            Assert.Contains("nosniff", response.Headers.GetValues("X-Content-Type-Options"));
        }

        [Theory]
        [InlineData(null, 401)]
        [InlineData("invalid", 401)]
        [InlineData("customer", 403)]
        [InlineData("users", 403)]
        [InlineData("catalog", 201)]
        public async Task Post_CatalogWrite_RequiresExactlyTheCatalogPermission(string? token, int status)
        {
            //Arrange
            await using var factory = new ApiFactory();
            using var client = factory.Client(token);

            //Acct
            var response = await client.PostAsJsonAsync("/api/v1/authors", new { Name = "Author", Slug = "author", Biography = "Biography" });

            //Assert
            Assert.Equal(status, (int)response.StatusCode);
            if (status == 201) Assert.Equal("https://localhost/api/v1/authors/42", response.Headers.Location?.AbsoluteUri);
            else Assert.Null(response.Headers.Location);
            if (status == 401) Assert.Contains(response.Headers.WwwAuthenticate, value => value.Scheme == "Bearer");
        }

        [Fact]
        public async Task Get_CurrentSession_UsesTheValidatedBearerIdentity()
        {
            //Arrange
            await using var factory = new ApiFactory();
            using var client = factory.Client("seller");

            //Acct
            var response = await client.GetAsync("/api/v1/auth/session");
            var data = await response.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();

            //Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("7", data.GetProperty("userId").GetString());
            Assert.Equal("9", data.GetProperty("sellerId").GetString());
        }

        [Fact]
        public async Task Post_ReviewWithForgedUserId_IsRejectedBeforeDispatch()
        {
            //Arrange
            await using var factory = new ApiFactory();
            using var client = factory.Client("customer");

            //Acct
            var response = await client.PostAsJsonAsync("/api/v1/books/1/reviews", new { Text = "Review", UserId = 999 });

            //Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task Get_PrivateEndpoint_RejectsHttp()
        {
            //Arrange
            await using var factory = new ApiFactory();
            using var client = factory.Client("customer");

            //Acct
            var response = await client.GetAsync("http://localhost/api/v1/auth/session");

            //Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task Post_Login_IsRateLimitedWithoutAValidAccount()
        {
            //Arrange
            await using var factory = new ApiFactory();
            using var client = factory.Client();
            HttpResponseMessage? response = null;

            //Acct
            for (var attempt = 0; attempt < 11; attempt++)
            {
                response?.Dispose();
                response = await client.PostAsJsonAsync("/api/v1/auth/tokens", new { Email = "missing@example.test", Password = "wrong-password" });
            }

            //Assert
            Assert.NotNull(response);
            Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
            response.Dispose();
        }
    }
}
