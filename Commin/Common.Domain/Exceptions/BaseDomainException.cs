namespace Common.Domain.Exceptions
{
    public abstract class BaseDomainException : Exception
    {
        public BaseDomainException()
        {
        }

        public BaseDomainException(string message) : base(message)
        {
        }
    }
}