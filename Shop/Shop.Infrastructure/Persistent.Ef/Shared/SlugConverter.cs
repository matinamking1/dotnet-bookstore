using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Shop.Domain.Shared.ValueObject;

namespace Shop.Infrastructure.Persistent.Ef.Shared
{
    internal sealed class SlugConverter : ValueConverter<Slug, string>
    {
        public SlugConverter() : base(slug => slug.Value, value => Slug.FromStoredValue(value)) { }
    }
}
