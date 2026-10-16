namespace Shop.Presentation.Facade.Formatting
{
    public static class NumberFormatter
    {
        public static string ToTomanText(this int price)
        {
            return $"{price:#,0} تومان";
        }

        public static string ToTomanText(this int? price)
        {
            return $"{price:#,0} تومان";
        }

        public static string ToGroupedText(this int price)
        {
            return $"{price:#,0}";
        }

        public static string ToGroupedText(this int? price)
        {
            return $"{price:#,0}";
        }
    }
}