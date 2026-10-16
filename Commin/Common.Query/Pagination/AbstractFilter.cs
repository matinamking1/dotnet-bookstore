using Common.Query.Pagination;

namespace Common.Query.Filter
{
    public abstract class AbstractFilter
    {
        public int EntityCount { get; private set; }
        public int CurrentPage { get; private set; }
        public int PageCount { get; private set; }
        public int StartPage { get; private set; }
        public int EndPage { get; private set; }
        public int Take { get; private set; }

        public void GeneratePaging(int entityCount, int take, int currentPage)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(entityCount);
            PageRequest.Validate(currentPage, take, int.MaxValue);
            EntityCount = entityCount;
            Take = take;
            CurrentPage = currentPage;
            PageCount = (int)(((long)entityCount + take - 1) / take);
            var visiblePage = Math.Min(currentPage, PageCount);
            StartPage = PageCount == 0 ? 0 : Math.Max(1, visiblePage - 4);
            EndPage = (int)Math.Min(PageCount, (long)visiblePage + 5);
        }
    }

    public abstract class AbstractFilter<TData, TParam> : AbstractFilter
        where TParam : AbstractFilterParam, new() where TData : AbstractDto
    {
        public List<TData> Data { get; set; } = new();
        public TParam FilterParams { get; set; } = new();
    }
}
