using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Shop.Presentation.Facade.Validation.Files
{
    public sealed class FileExtensionAttribute : ValidationAttribute, IClientModelValidator
    {
        private readonly string _extension;
        public FileExtensionAttribute(string extension)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(extension);
            _extension = extension.TrimStart('.').ToLowerInvariant();
            ErrorMessage = "پسوند فایل نامعتبر است";
        }
        public override bool IsValid(object? value) => value == null || value is IFormFile file &&
            string.Equals(Path.GetExtension(file.FileName), "." + _extension, StringComparison.OrdinalIgnoreCase);
        public void AddValidation(ClientModelValidationContext context)
        {
            context.Attributes.TryAdd("data-val", "true");
            context.Attributes.TryAdd("accept", "." + _extension);
            context.Attributes.TryAdd("data-val-fileextension", ErrorMessage ?? "پسوند فایل نامعتبر است");
            context.Attributes.TryAdd("data-val-fileextension-extension", _extension);
        }
    }
}
