using Common.Domain;
using Common.Domain.Exceptions;

namespace Shop.Domain.Shared
{
    public static class DomainGuard
    {
        public static string Text(string? value, string name, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Trim().Length > maxLength)
                throw new InvalidDomainException($"{name} نامعتبر است");
            return value.Trim();
        }

        public static T Required<T>(T? value, string name) where T : class =>
            value ?? throw new NullOrEmptyDomainException($"{name} نباید null باشد");

        public static List<T> Items<T>(IEnumerable<T>? values, string name) where T : class
        {
            var items = Required(values, name).ToList();
            if (items.Any(x => x == null))
                throw new NullOrEmptyDomainException($"{name} نباید عضو null داشته باشد");
            return items;
        }

        public static long Id(long value, string name)
        {
            if (value <= 0) throw new InvalidDomainException($"{name} نامعتبر است");
            return value;
        }

        public static int Positive(int value, string name)
        {
            if (value <= 0) throw new InvalidDomainException($"{name} باید مثبت باشد");
            return value;
        }

        public static decimal Amount(decimal value, string name, bool allowZero = false)
        {
            // Amounts are IRR, persisted as decimal(18,2).
            if (value < 0 || (!allowZero && value == 0) || value > 9999999999999999.99m || decimal.Round(value, 2) != value)
                throw new InvalidDomainException($"{name} نامعتبر است");
            return value;
        }

        public static T EnumValue<T>(T value) where T : struct, Enum
        {
            if (!Enum.IsDefined(value)) throw new InvalidDomainException("وضعیت نامعتبر است");
            return value;
        }

        public static string Phone(string value)
        {
            value = Text(value, "شماره موبایل", 11);
            if (value.Length != 11 || !value.StartsWith("09", StringComparison.Ordinal) || !value.All(char.IsAsciiDigit))
                throw new InvalidDomainException("شماره موبایل نامعتبر است");
            return value;
        }

        public static string NationalCode(string value)
        {
            if (!value.IsValidNationalCode()) throw new InvalidDomainException("کد ملی نامعتبر است");
            return value;
        }

        public static string PostalCode(string value)
        {
            if (value == null || value.Length != 10 || !value.All(char.IsAsciiDigit))
                throw new InvalidDomainException("کد پستی باید ده رقم باشد");
            return value;
        }
    }
}
