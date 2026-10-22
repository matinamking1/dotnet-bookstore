using Shop.Application.Catalog.Editions.Create;
using Shop.Application.Catalog.Editions.Edit;
using Shop.Domain.Catalog.Editions.Enums;

namespace Test.Application.Catalog.Editions.Support
{
    internal sealed class EditionCommandInput
    {
        public long BookId { get; set; } = 42;
        public long Id { get; set; } = 84;
        public string? Isbn { get; set; } = "0-306-40615-2";
        public string? Publisher { get; set; } = "Updated publisher";
        public string? Translator { get; set; } = "Updated translator";
        public string? Language { get; set; } = "fa";
        public int PublicationYear { get; set; } = 2025;
        public int EditionNumber { get; set; } = 2;
        public int PageCount { get; set; } = 321;
        public BookFormat Format { get; set; } = BookFormat.Hardcover;

        public CreateBookEditionCommand Create() => new(BookId, Isbn, Publisher!, Translator, Language!,
            PublicationYear, EditionNumber, PageCount, Format);

        public EditBookEditionCommand Edit() => new(Id, Isbn, Publisher!, Translator, Language!,
            PublicationYear, EditionNumber, PageCount, Format);

        public static IEnumerable<EditionCommandInput> ValidInputs()
        {
            yield return new();
            yield return new() { Isbn = null, Translator = null };
            yield return new() { Isbn = " 978-0-306-40615-7 " };
            yield return new() { Isbn = "0-8044-2957-x" };
            yield return new() { Isbn = "9790000000001" };
            yield return new() { Publisher = "ناشر", Language = "فارسی", Translator = "مترجم" };
            yield return new()
            {
                Publisher = " " + new string('p', 200) + " ", Language = " " + new string('l', 50) + " ",
                Translator = " " + new string('t', 200) + " "
            };
            yield return new() { PublicationYear = 1, EditionNumber = 1, PageCount = 1, Format = BookFormat.Paperback };
            yield return new()
            {
                PublicationYear = 9999, EditionNumber = int.MaxValue, PageCount = int.MaxValue,
                Format = BookFormat.Pocket
            };
        }

        public static IEnumerable<(EditionCommandInput Input, string Property)> InvalidInputs()
        {
            foreach (var value in new string?[]
                         { null, "", " ", "\t\r\n", new string('p', 201), " " + new string('p', 201) + " " })
                yield return (new() { Publisher = value }, "Publisher");
            foreach (var value in new string?[]
                         { null, "", " ", "\t\r\n", new string('l', 51), " " + new string('l', 51) + " " })
                yield return (new() { Language = value }, "Language");
            foreach (var value in new[] { "", " ", "\t\r\n", new string('t', 201), " " + new string('t', 201) + " " })
                yield return (new() { Translator = value }, "Translator");
            foreach (var value in new[] { 0, 10000, int.MinValue, int.MaxValue })
                yield return (new() { PublicationYear = value }, "PublicationYear");
            foreach (var value in new[] { 0, -1, int.MinValue })
            {
                yield return (new() { EditionNumber = value }, "EditionNumber");
                yield return (new() { PageCount = value }, "PageCount");
            }

            yield return (new() { Format = (BookFormat)(-1) }, "Format");
            yield return (new() { Format = (BookFormat)int.MaxValue }, "Format");
            foreach (var value in new[]
                     {
                         "", " ", "---", "9780306406158", "0306406153", "9770000000003", "978030640615",
                         "97803064061570", "X306406152", "978030640615X", "۹۷۸۰۳۰۶۴۰۶۱۵۷", "٩٧٨٠٣٠٦٤٠٦١٥٧",
                         "978\t0306406157"
                     })
                yield return (new() { Isbn = value }, "Isbn");
        }
    }
}