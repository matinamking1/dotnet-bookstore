using Common.Application.Files;
using Shop.Application.Catalog.Books.Create;
using Shop.Application.Catalog.Books.Edit;
using Shop.Domain.Catalog.Shared.ValueObject;

namespace Test.Application.Catalog.Books.Support
{
    internal sealed class BookCommandInput
    {
        public string? Title { get; set; } = "Updated Book";
        public string? Description { get; set; } = "Description";
        public string? Slug { get; set; } = "Updated Book";
        public long CategoryId { get; set; } = 1;
        public long SubCategoryId { get; set; } = 2;
        public long SecondarySubCategoryId { get; set; } = 3;
        public SeoData? Seo { get; set; } = SeoData.CreateEmpty();
        public IReadOnlyList<long>? AuthorIds { get; set; } = new long[] { 10, 11 };
        public Dictionary<string, string>? Specifications { get; set; } = new() { ["Age"] = "Adult" };

        // Null-forgiving is intentional: these factories also construct invalid input for rejection tests.
        public CreateBookCommand Create(IUploadedFile? image) => new(Title!, image!, Description!, CategoryId,
            SubCategoryId, SecondarySubCategoryId, Slug!, Seo!, Specifications!, AuthorIds!);

        public EditBookCommand Edit(IUploadedFile? image, long id = 42) => new(id, Title!, image, Description!,
            CategoryId,
            SubCategoryId, SecondarySubCategoryId, Slug!, Seo!, Specifications!, AuthorIds!);

        public static IEnumerable<(BookCommandInput Input, string Property)> InvalidInputs()
        {
            foreach (var value in new string?[] { null, "", " ", new string('t', 201) })
                yield return (new() { Title = value }, "Title");
            foreach (var value in new string?[] { null, "", " ", new string('d', 20001) })
                yield return (new() { Description = value }, "Description");
            foreach (var value in new string?[] { null, "", " ", "---", "name\nbook", new string('s', 201) })
                yield return (new() { Slug = value }, "Slug");
            foreach (var value in new[] { 0L, -1L })
            {
                yield return (new() { CategoryId = value }, "CategoryId");
                yield return (new() { SubCategoryId = value }, "SubCategoryId");
                yield return (new() { SecondarySubCategoryId = value }, "SecondarySubCategoryId");
            }

            yield return (new() { SubCategoryId = 1 }, "SubCategoryId");
            yield return (new() { SecondarySubCategoryId = 1 }, "SecondarySubCategoryId");
            yield return (new() { SecondarySubCategoryId = 2 }, "SecondarySubCategoryId");
            yield return (new() { Seo = null }, "SeoData");
            foreach (var ids in new IReadOnlyList<long>?[]
                         { null, Array.Empty<long>(), new long[] { 0 }, new long[] { -1 }, new long[] { 10, 10 } })
                yield return (new() { AuthorIds = ids }, "AuthorIds");
            yield return (new() { Specifications = null }, "Specifications");
            foreach (var specifications in new Dictionary<string, string>[]
                     {
                         new() { [""] = "Value" }, new() { [" "] = "Value" }, new() { [new string('k', 51)] = "Value" },
                         new() { ["Key"] = null! }, new() { ["Key"] = "" }, new() { ["Key"] = " " },
                         new() { ["Key"] = new string('v', 101) }, new() { ["Key"] = "One", ["key"] = "Two" },
                         new() { ["Key"] = "One", [" Key "] = "Two" }
                     })
                yield return (new() { Specifications = specifications }, "Specifications");
        }

        public static IEnumerable<BookCommandInput> ValidInputs()
        {
            yield return new();
            yield return new() { Title = "کتاب", Slug = "نام کتاب", Description = "توضیحات", Specifications = new() };
            yield return new()
            {
                Title = "  " + new string('t', 200) + "  ", Description = "  " + new string('d', 20000) + "  ",
                Slug = "  " + new string('s', 200) + "  ", AuthorIds = new long[] { long.MaxValue },
                Specifications = new() { [" " + new string('k', 50) + " "] = " " + new string('v', 100) + " " }
            };
        }
    }
}