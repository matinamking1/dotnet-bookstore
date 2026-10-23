using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Shop.Api.Security;
using Shop.Domain.Identity.Roles.Enums;
using Shop.Presentation.Facade.Security;
using Shop.Query.Security;

namespace Test.Presentation.Facade.Security
{
    public sealed class PermissionBoundaryTests
    {
        [Fact]
        public void Actor_WhenOnlyUsersPermissionGranted_DoesNotBecomeAnAdministratorForOtherFeatures()
        {
            //Arrange
            var principal = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, "7"), new Claim("permission", "4")
            }, "test"));
            var actor = new CurrentActor(new HttpContextAccessor { HttpContext = new DefaultHttpContext { User = principal } });
            var query = new QueryAccess(actor);

            //Acct
            actor.RequirePermission(Permission.ManageUsers);
            Action roles = () => actor.RequirePermission(Permission.ManageRoles);
            Action catalog = () => query.RequireAdministrator(Permission.ManageCatalog);
            Action anotherOrderOwner = () => query.ScopeUser(99);

            //Assert
            Assert.False(actor.IsAdministrator);
            Assert.Throws<FacadeAccessException>(roles);
            Assert.Throws<QueryAccessDeniedException>(catalog);
            Assert.Throws<QueryAccessDeniedException>(anotherOrderOwner);
        }
    }
}
