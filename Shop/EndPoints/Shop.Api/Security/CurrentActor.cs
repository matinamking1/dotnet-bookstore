using System.Security.Claims;
using Shop.Domain.Identity.Roles.Enums;
using Shop.Presentation.Facade.Security;
using Shop.Query.Security;

namespace Shop.Api.Security
{
    public sealed class CurrentActor : ICurrentActor, IQueryIdentity
    {
        private readonly IHttpContextAccessor _http;
        public CurrentActor(IHttpContextAccessor http) => _http = http;
        private ClaimsPrincipal Principal => _http.HttpContext?.User ?? new ClaimsPrincipal();
        public long? UserId => PositiveId(Principal.FindFirstValue(ClaimTypes.NameIdentifier));
        public long? SellerId => PositiveId(Principal.FindFirstValue("seller_id"));
        public bool IsAdministrator => Enum.GetValues<Permission>().All(HasPermission);
        public bool HasPermission(Permission permission) => Principal.Identity?.IsAuthenticated == true &&
            Principal.HasClaim("permission", ((int)permission).ToString(System.Globalization.CultureInfo.InvariantCulture));
        public long RequireUserId() => UserId ?? throw new FacadeAccessException(false);
        public long RequireSellerId()
        {
            RequireUserId();
            return SellerId ?? throw new FacadeAccessException(true);
        }
        public Guid RequireSessionId() => Guid.TryParseExact(Principal.FindFirstValue("session_id"), "N", out var id)
            ? id : throw new FacadeAccessException(false);
        public void RequirePermission(Permission permission)
        {
            RequireUserId();
            if (!HasPermission(permission)) throw new FacadeAccessException(true);
        }
        private static long? PositiveId(string? value) => long.TryParse(value, out var id) && id > 0 ? id : null;
    }
}
