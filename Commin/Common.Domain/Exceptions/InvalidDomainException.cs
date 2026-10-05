namespace Common.Domain.Exceptions
{
    public class InvalidDomainException : BaseDomainException
    {
        public InvalidDomainException()
        {
        }

        public InvalidDomainException(string message) : base(message)
        {
        }
    }
}