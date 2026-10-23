namespace Shop.Api.Shared
{
    public sealed class UnconfiguredPaymentException : Exception
    {
        public UnconfiguredPaymentException() : base("Payment verification adapter is not configured.") { }
    }
}
