namespace Common.Query.Filter
{
    public abstract class AbstractBaseFilterParam
    {
        public int PageId { get; set; } = 1;
        public int Take { get; set; } = 10;
    }
}