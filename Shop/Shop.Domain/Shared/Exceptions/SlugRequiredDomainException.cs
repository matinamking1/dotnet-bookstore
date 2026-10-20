using Common.Domain.Exceptions;

namespace Shop.Domain.Shared.Exceptions
{
    public sealed class SlugRequiredDomainException : InvalidDomainException
    {
        public SlugRequiredDomainException() : base("اسلاگ نباید خالی باشد")
        {
        }
    }
}