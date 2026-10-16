namespace Common.Domain.Utils
{
    public static class TextHelper
    {
        public static bool IsText(this string? value)
        {
            return !string.IsNullOrWhiteSpace(value) && !value.All(char.IsDigit);
        }

        public static string SetUnReadableEmail(this string email)
        {
            ArgumentNullException.ThrowIfNull(email);
            var separatorIndex = email.IndexOf('@');
            var localPart = separatorIndex < 0 ? email : email[..separatorIndex];
            return localPart.Length == 0 ? "..." : localPart[..1] + "...";
        }

        public static string ToSlug(this string url)
        {
            ArgumentNullException.ThrowIfNull(url);
            return url.Trim().ToLowerInvariant()
                .Replace("$", "")
                .Replace("+", "")
                .Replace("%", "")
                .Replace("?", "")
                .Replace("^", "")
                .Replace("*", "")
                .Replace("@", "")
                .Replace("!", "")
                .Replace("#", "")
                .Replace("&", "")
                .Replace("~", "")
                .Replace("(", "")
                .Replace("=", "")
                .Replace(")", "")
                .Replace("/", "")
                .Replace(@"\", "")
                .Replace(".", "")
                .Replace(" ", "-");
        }

        public static bool IsUniCode(this string value)
        {
            ArgumentNullException.ThrowIfNull(value);
            return value.Any(x => x > 255);
        }
    }
}
