using System.Text.RegularExpressions;

namespace Common.Domain.Utils
{
    public static class TextHelper
    {
        public static bool IsText(this string value)
        {
            var isNumber = Regex.IsMatch(value, @"^\d+$");
            return !isNumber;
        }

        public static string SetUnReadableEmail(this string email)
        {
            email = email.Split("@")[0];
            var emailLenght = email.Length;
            email = "..." + email.Substring(0, emailLenght - 1);

            return email;
        }

        public static string ToSlug(this string url)
        {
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
            return value.Any(x => x > 255);
        }
    }
}