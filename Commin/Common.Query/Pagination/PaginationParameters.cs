namespace Common.Query.Pagination
{
    public abstract class PaginationParameters
    {
        public int PageId { get; set; } = 1;
        public int Take { get; set; } = 10;
    }
}
