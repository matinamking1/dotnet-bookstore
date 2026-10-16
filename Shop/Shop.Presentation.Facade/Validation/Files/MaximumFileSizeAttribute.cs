using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Shop.Presentation.Facade.Validation.Files
{
    public sealed class MaximumFileSizeAttribute : ValidationAttribute, IClientModelValidator
    {
        private readonly long _maximumBytes;
        public MaximumFileSizeAttribute(int megabytes)
        {
            if (megabytes <= 0) throw new ArgumentOutOfRangeException(nameof(megabytes));
            _maximumBytes = (long)megabytes * 1024 * 1024;
            ErrorMessage = "حجم فایل بیش از حد مجاز است";
        }
        public override bool IsValid(object? value) => value == null || value is IFormFile file &&
            file.Length >= 0 && file.Length <= _maximumBytes;
        public void AddValidation(ClientModelValidationContext context)
        {
            context.Attributes.TryAdd("data-val", "true");
            context.Attributes.TryAdd("data-val-maximumfilesize", ErrorMessage ?? "حجم فایل بیش از حد مجاز است");
            context.Attributes.TryAdd("data-val-maximumfilesize-bytes", _maximumBytes.ToString(System.Globalization.CultureInfo.InvariantCulture));
        }
    }
}
