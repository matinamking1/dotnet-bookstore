using Common.Domain.Exceptions;

namespace Shop.Domain.Shared.Exceptions
{
    public sealed class SlugTooLongDomainException : InvalidDomainException
    {
        public int MaximumLength { get; }

        public SlugTooLongDomainException(int maximumLength) : base($"اسلاگ نباید بیش از {maximumLength} نویسه باشد")
        {
            MaximumLength = maximumLength;
        }
    }
}