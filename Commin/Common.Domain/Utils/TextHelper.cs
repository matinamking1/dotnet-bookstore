using System.Text;
using System.Text.RegularExpressions;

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

        public static string ToSlug(this string value)
        {
            ArgumentNullException.ThrowIfNull(value);

            var slug = value
                .Normalize(NormalizationForm.FormC)
                .Trim()
                .ToLowerInvariant()
                .Normalize(NormalizationForm.FormC);

            slug = slug.Replace('\u200C', '-');

            slug = Regex.Replace(slug, @"[\s/\\]+", "-");

            slug = Regex.Replace(slug, @"[^\p{L}\p{M}\p{N}-]+", "-");

            slug = Regex.Replace(slug, @"-{2,}", "-");

            return slug.Trim('-');
        }

        public static bool IsUniCode(this string value)
        {
            ArgumentNullException.ThrowIfNull(value);
            return value.Any(x => x > 255);
        }
    }
}