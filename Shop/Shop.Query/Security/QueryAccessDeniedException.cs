namespace Shop.Query.Security
{
    public sealed class QueryAccessDeniedException : Exception
    {
        public QueryAccessDeniedException() : base("Access to this query is not permitted.")
        {
        }
    }
}