using Common.Application.Files;
using Shop.Application.Content.Sliders.Create;
using Shop.Application.Content.Sliders.Edit;

namespace Test.Application.Content.Sliders.Support
{
    internal sealed class SliderCommandInput
    {
        public long Id { get; set; } = 42;
        public string? Title { get; set; } = "Updated title";
        public string? Link { get; set; } = "/books";
        public CreateSliderCommand Create(IUploadedFile? image) => new(Title!, Link!, image!);
        public EditSliderCommand Edit(IUploadedFile? image) => new(Title!, Link!, image, Id);

        public static IEnumerable<SliderCommandInput> ValidInputs()
        {
            yield return new() { Title = "A", Link = "/" };
            yield return new() { Title = "کتاب‌های تازه", Link = "/کتاب" };
            yield return new() { Link = "https://example.test/books" };
            yield return new() { Title = new string('t', 120), Link = new string('l', 500) };
            yield return new()
                { Title = "  " + new string('t', 120) + "  ", Link = "  " + new string('l', 500) + "  " };
            yield return new() { Title = "  Updated title  ", Link = "  /books  " };
        }

        public static IEnumerable<(SliderCommandInput Input, string Property)> InvalidInputs()
        {
            foreach (var title in new string?[]
                         { null, "", " ", "\t\r\n", new string('t', 121), "  " + new string('t', 121) + "  " })
                yield return (new() { Title = title }, "Title");
            foreach (var link in new string?[]
                         { null, "", " ", "\t\r\n", new string('l', 501), "  " + new string('l', 501) + "  " })
                yield return (new() { Link = link }, "Link");
        }
    }
}