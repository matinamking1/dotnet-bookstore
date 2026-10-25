using Common.Domain.Utils;
using Shop.Domain.Shared.Exceptions;

namespace Shop.Domain.Shared.ValueObject
{
    public sealed record Slug
    {
        public const int MaximumLength = 200;
        public string Value { get; init; }

        public Slug(string? value) : this(value, normalize: true)
        {
        }

        private Slug(string? value, bool normalize)
        {
            Validate(value, normalize);

            var result = normalize ? value.ToSlug() : value;

            if (result.Length == 0)
                throw new InvalidSlugDomainException();

            Value = result;
        }

        public static Slug FromStoredValue(string value) => new(value, normalize: false);

        private static void Validate([System.Diagnostics.CodeAnalysis.NotNull] string? value, bool normalize)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new SlugRequiredDomainException();

            if ((normalize ? value.Trim().Length : value.Length) > MaximumLength)
                throw new SlugTooLongDomainException(MaximumLength);

            if (value.Any(char.IsControl))
                throw new InvalidSlugDomainException();
        }

        public override string ToString() => Value;
    }
}