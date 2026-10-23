namespace Common.Query.Pagination
{
    public static class PageRequest
    {
        public static int CalculateOffset(int page, int take, int maximumTake = 100)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(page, 1);
            ArgumentOutOfRangeException.ThrowIfLessThan(take, 1);
            ArgumentOutOfRangeException.ThrowIfLessThan(maximumTake, 1);
            if (take > maximumTake) throw new ArgumentOutOfRangeException(nameof(take));
            var skip = ((long)page - 1) * take;
            if (skip > int.MaxValue) throw new ArgumentOutOfRangeException(nameof(page));
            return (int)skip;
        }
    }
}
