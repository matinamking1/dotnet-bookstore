using Shop.Application.Catalog.Categories.Create;
using Shop.Application.Catalog.Categories.Edit;
using Shop.Application.Catalog.Categories.CreateChild;
using Shop.Domain.Catalog.Shared.ValueObject;

namespace Test.Application.Catalog.Categories.Support
{
    internal sealed class CategoryCommandInput
    {
        public long Id { get; set; } = 42;
        public string? Title { get; set; } = "Updated Category";
        public string? Slug { get; set; } = "Updated Category";
        public SeoData? Seo { get; set; } = ValidSeo();

        // Null-forgiving intentionally constructs invalid input for rejection tests.
        public CreateCategoryCommand Create() => new(Title!, Slug!, Seo);
        public EditCategoryCommand Edit() => new(Id, Title!, Slug, Seo);
        public CreateChildCategoryCommand CreateChild() => new(Id, Title!, Slug, Seo);

        public static SeoData ValidSeo(string canonical = "/categories/books") =>
            new("Meta title", "Meta description", "Books", true, canonical, "Schema");

        public static IEnumerable<CategoryCommandInput> ValidInputs()
        {
            yield return new();
            yield return new() { Title = "A", Slug = "a" };
            yield return new() { Title = "دسته کتاب", Slug = "دسته کتاب" };
            yield return new() { Title = "  Updated  ", Slug = "Category/Book.Title" };
            yield return new()
                { Title = new string('t', 200), Slug = new string('s', 200), Seo = ValidSeo(new string('c', 500)) };
            yield return new()
            {
                Title = "  " + new string('t', 200) + "  ", Slug = "  " + new string('s', 200) + "  ",
                Seo = ValidSeo("  " + new string('c', 500) + "  ")
            };
        }

        public static IEnumerable<(CategoryCommandInput Input, string Property)> InvalidInputs()
        {
            foreach (var value in new string?[]
                         { null, "", " ", "\t\r\n", new string('t', 201), "  " + new string('t', 201) + "  " })
                yield return (new() { Title = value }, "Title");
            foreach (var value in new string?[]
                         { null, "", " ", "---", ".../!!!", "category\nname", "category\0name", new string('s', 201) })
                yield return (new() { Slug = value }, "Slug");
            yield return (new() { Seo = null }, "SeoData");
            yield return (new() { Seo = SeoData.CreateEmpty() }, "SeoData");
            yield return (new() { Seo = ValidSeo(new string('c', 501)) }, "SeoData");
            yield return (new() { Seo = ValidSeo(new string('c', 2000)) }, "SeoData");
        }
    }
}