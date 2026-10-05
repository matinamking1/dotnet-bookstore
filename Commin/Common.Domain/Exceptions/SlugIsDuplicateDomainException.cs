namespace Common.Domain.Exceptions
{
    public class SlugIsDuplicateDomainException : BaseDomainException
    {
        public SlugIsDuplicateDomainException()
        {
        }

        public SlugIsDuplicateDomainException(string message) : base(message)
        {
        }
    }
}