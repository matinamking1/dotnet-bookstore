namespace Shop.Presentation.Facade.Security
{
    public sealed class FacadeAccessException : Exception
    {
        public bool IsAuthenticated { get; }
        public FacadeAccessException(bool isAuthenticated) : base("Access denied.") => IsAuthenticated = isAuthenticated;
    }
}
