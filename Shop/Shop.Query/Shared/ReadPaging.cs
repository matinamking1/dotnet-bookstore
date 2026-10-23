using Common.Query.Pagination;
using Microsoft.EntityFrameworkCore;

namespace Shop.Query.Shared
{
    internal static class ReadPaging
    {
        public static async Task<PagedResult<T>> Read<T>(IQueryable<T> ordered, int page, int take,
            CancellationToken token)
        {
            var skip = PageRequest.CalculateOffset(page, take);
            token.ThrowIfCancellationRequested();
            var count = await ordered.CountAsync(token);
            token.ThrowIfCancellationRequested();
            if (skip >= count) return new PagedResult<T>(count, Array.Empty<T>());
            var items = await ordered.Skip(skip).Take(take).ToListAsync(token);
            return new PagedResult<T>(count, items);
        }
    }
}