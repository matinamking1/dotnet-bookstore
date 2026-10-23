using Shop.Domain.Identity.Roles.Enums;

namespace Shop.Presentation.Facade.Security
{
    public interface ICurrentActor
    {
        long RequireUserId();
        Guid RequireSessionId();
        long RequireSellerId();
        void RequirePermission(Permission permission);
    }
}
