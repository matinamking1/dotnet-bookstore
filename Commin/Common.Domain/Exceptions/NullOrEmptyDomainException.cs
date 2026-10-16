namespace Common.Domain.Exceptions
{
    public class NullOrEmptyDomainException : BaseDomainException
    {
        public NullOrEmptyDomainException()
        {
        }

        public NullOrEmptyDomainException(string message) : base(message)
        {
        }

        public static void CheckString(string? value, string nameofField)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new NullOrEmptyDomainException($"{nameofField} Is Null Or Empty");
        }
    }
}
