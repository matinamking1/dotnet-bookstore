using Common.Application.Files;
using Common.Domain;
using FluentValidation;

namespace Common.Application.Validation
{
    public static class FluentValidationExtensions
    {
        public static IRuleBuilderOptionsConditions<T, TFile> ValidImageFile<T, TFile>(
            this IRuleBuilder<T, TFile> ruleBuilder, IFileContentValidator contentValidator,
            string errorMessage = "تصویر نامعتبر است") where TFile : IUploadedFile?
        {
            return ruleBuilder.CustomAsync(async (file, context, token) =>
            {
                if (file != null && !await contentValidator.IsImageAsync(file, token)) context.AddFailure(errorMessage);
            });
        }

        public static IRuleBuilderOptionsConditions<T, string> ValidNationalId<T>(
            this IRuleBuilder<T, string> ruleBuilder, string errorMessage = "کدملی نامعتبر است") =>
            ruleBuilder.Custom((value, context) =>
            {
                if (!IranianNationalIdChecker.IsValid(value)) context.AddFailure(errorMessage);
            });

        public static IRuleBuilderOptionsConditions<T, string> ValidPhoneNumber<T>(
            this IRuleBuilder<T, string> ruleBuilder, string errorMessage = ValidationMessages.InvalidPhoneNumber) =>
            ruleBuilder.Custom((value, context) =>
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length != 11 ||
                    !value.StartsWith("09", StringComparison.Ordinal) || !value.All(char.IsAsciiDigit))
                    context.AddFailure(errorMessage);
            });
    }
}
