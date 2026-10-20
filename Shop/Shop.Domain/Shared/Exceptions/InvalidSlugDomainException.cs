using Common.Domain.Exceptions;

namespace Shop.Domain.Shared.Exceptions
{
    public sealed class InvalidSlugDomainException : InvalidDomainException
    {
        public InvalidSlugDomainException() : base("اسلاگ پس از نرمال‌سازی معتبر نیست یا نویسه کنترلی دارد")
        {
        }
    }
}