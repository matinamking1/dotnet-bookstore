namespace Common.Query.Pagination
{
    public sealed record PagedResult<T>(int TotalCount, IReadOnlyList<T> Items);
}
