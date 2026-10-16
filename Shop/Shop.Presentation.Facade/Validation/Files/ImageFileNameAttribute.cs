using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Shop.Presentation.Facade.Validation.Files
{
    public sealed class ImageFileNameAttribute : ValidationAttribute, IClientModelValidator
    {
        public ImageFileNameAttribute() => ErrorMessage = "نام فایل تصویر نامعتبر است";
        public override bool IsValid(object? value) => value == null || value is IFormFile file &&
            Common.Application.Files.ImageFileNamePolicy.Allows(file.FileName);
        public void AddValidation(ClientModelValidationContext context)
        {
            context.Attributes.TryAdd("data-val", "true");
            context.Attributes.TryAdd("accept", ".png,.jpg,.jpeg,.bmp,.gif,.tif,.tiff");
            context.Attributes.TryAdd("data-val-imagefilename", ErrorMessage ?? "نام فایل تصویر نامعتبر است");
        }
    }
}
