namespace Shop.Query.Shared
{
    internal static class QueryInput
    {
        public static void Id(long value) => ArgumentOutOfRangeException.ThrowIfLessThan(value, 1);

        public static void Text(string? value, int maximum = 200)
        {
            if (value?.Length > maximum) throw new ArgumentException("Search text exceeds the allowed length.");
        }

        public static void Enum<T>(T? value) where T : struct, Enum
        {
            if (value.HasValue && !System.Enum.IsDefined(value.Value))
                throw new ArgumentException("Invalid filter value.");
        }

        public static void Dates(DateTime? start, DateTime? end)
        {
            if (start?.Date > end?.Date) throw new ArgumentException("Invalid date range.");
        }
    }
}