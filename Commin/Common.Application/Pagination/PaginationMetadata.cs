namespace Common.Application.Pagination
{
    public class PaginationMetadata
    {
        public int EntityCount { get; private set; }
        public int CurrentPage { get; private set; }
        public int PageCount { get; private set; }
        public int StartPage { get; private set; }
        public int EndPage { get; private set; }
        public int Take { get; private set; }

        public void GeneratePaging(int entityCount, int take, int currentPage)
        {
            if (entityCount < 0) throw new ArgumentOutOfRangeException(nameof(entityCount));
            if (take <= 0) throw new ArgumentOutOfRangeException(nameof(take));
            if (currentPage <= 0) throw new ArgumentOutOfRangeException(nameof(currentPage));
            PageCount = (int)Math.Ceiling(entityCount / (double)take);
            CurrentPage = Math.Clamp(currentPage, 1, Math.Max(1, PageCount));
            EndPage = (int)Math.Min((long)CurrentPage + 5, PageCount);
            EntityCount = entityCount;
            Take = take;
            StartPage = PageCount == 0 ? 0 : Math.Max(1, CurrentPage - 4);
        }
    }
}
