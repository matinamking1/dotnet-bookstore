namespace Common.Domain
{
    public static class IranianNationalIdChecker
    {
        public static bool IsValidNationalCode(this string? nationalId)
        {
            if (nationalId == null || nationalId.Length != 10 || !nationalId.All(char.IsAsciiDigit) ||
                nationalId.All(c => c == nationalId[0])) return false;
            var sum = 0;
            for (var i = 0; i < 9; i++) sum += (nationalId[i] - '0') * (10 - i);
            var remainder = sum % 11;
            return nationalId[9] - '0' == (remainder < 2 ? remainder : 11 - remainder);
        }

        public static bool IsValid(string? nationalId) => nationalId.IsValidNationalCode();
    }
}
