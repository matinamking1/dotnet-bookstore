namespace Common.Application.Validation
{
    public static class ValidationMessages
    {
        public const string Required = "وارد کردن این فیلد اجباری است";
        public const string InvalidPhoneNumber = "شماره تلفن نامعتبر است";
        public const string NotFound = "اطلاعات درخواستی یافت نشد";
        public const string MaxLength = "تعداد کاراکتر های وارد شده بیشتر از حد مجاز است";
        public const string MinLength = "تعداد کاراکتر های وارد شده کمتر از حد مجاز است";

        public static string RequiredField(string field) => $"{field} اجباری است ";
        public static string MaximumLength(string field, int maxLength) => $"{field} باید حداکثر {maxLength} کاراکتر باشد";

        public static string MinimumLength(string field, int minLength) =>
            $"{field} باید حداقل {minLength} کاراکتر باشد";
        public static string MinimumValue(string field, int minimum) => $"{field} باید حداقل {minimum} باشد";
    }
}