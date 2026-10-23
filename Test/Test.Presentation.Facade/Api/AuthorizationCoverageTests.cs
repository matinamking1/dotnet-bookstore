using System.Net;
using System.Reflection;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.Extensions.DependencyInjection;
using Shop.Api.Controllers.Catalog.Authors;
using Shop.Presentation.Facade;

namespace Test.Presentation.Facade.Api
{
    public sealed class AuthorizationCoverageTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;
        public AuthorizationCoverageTests(ApiFactory factory) => _factory = factory;
        public static IEnumerable<object[]> ProtectedRoutes()
        {
            foreach (var controller in typeof(AuthorController).Assembly.GetTypes()
                         .Where(type => type.IsPublic && !type.IsAbstract && typeof(ControllerBase).IsAssignableFrom(type)))
            {
                var prefix = controller.GetCustomAttribute<RouteAttribute>()?.Template ?? string.Empty;
                foreach (var method in controller.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly))
                {
                    var route = method.GetCustomAttribute<HttpMethodAttribute>();
                    if (route == null || method.GetCustomAttribute<AllowAnonymousAttribute>() != null) continue;
                    var path = "/" + prefix.Trim('/') + "/" + (route.Template ?? string.Empty);
                    path = System.Text.RegularExpressions.Regex.Replace(path, "\\{[^}]+\\}", "1");
                    yield return new object[] { route.HttpMethods.Single(), path, string.Empty, 401 };
                    if (method.GetCustomAttribute<AuthorizeAttribute>()?.Policy != null)
                        yield return new object[] { route.HttpMethods.Single(), path, "customer", 403 };
                }
            }
        }

        [Theory]
        [MemberData(nameof(ProtectedRoutes))]
        public async Task Endpoints_WhenUnauthorizedOrUnderprivileged_RejectBeforeBusinessDispatch(
            string method, string path, string token, int expected)
        {
            //Arrange
            using var client = _factory.Client(string.IsNullOrEmpty(token) ? null : token);
            using var request = new HttpRequestMessage(new HttpMethod(method), path);
            if (method is not "GET" and not "DELETE") request.Content = new StringContent("{}", Encoding.UTF8, "application/json");

            //Acct
            var response = await client.SendAsync(request);

            //Assert
            Assert.Equal(expected, (int)response.StatusCode);
        }

        [Fact]
        public void Facades_WhenComposed_AllExplicitInterfacesAndControllersResolve()
        {
            //Arrange
            using var scope = _factory.Services.CreateScope();
            var contracts = typeof(FacadeBootstrapper).Assembly.GetTypes()
                .Where(type => type.IsInterface && type.Name.EndsWith("Facade", StringComparison.Ordinal)).ToArray();

            //Acct
            var instances = contracts.Select(scope.ServiceProvider.GetRequiredService).ToArray();

            //Assert
            Assert.True(instances.Length >= 17);
            Assert.All(instances, Assert.NotNull);
            foreach (var controller in typeof(AuthorController).Assembly.GetTypes()
                         .Where(type => type.IsPublic && !type.IsAbstract && typeof(ControllerBase).IsAssignableFrom(type)))
                Assert.NotNull(scope.ServiceProvider.GetRequiredService(controller));
        }
    }
}
