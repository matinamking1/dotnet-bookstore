using Common.Application.Files;
using Shop.Application.Content.Banners.Create;
using Shop.Application.Content.Banners.Edit;
using Shop.Domain.Content.Enums;

namespace Test.Application.Content.Banners.Support
{
    internal sealed class BannerCommandInput
    {
        public long Id { get; set; } = 42;
        public string? Link { get; set; } = "/books";
        public BannerPosition Position { get; set; } = (BannerPosition)1;
        public CreateBannerCommand Create(IUploadedFile? image) => new(Link!, image!, Position);
        public EditBannerCommand Edit(IUploadedFile? image) => new(Id, Link!, image, Position);

        public static IEnumerable<BannerCommandInput> ValidInputs()
        {
            foreach (var position in Enum.GetValues<BannerPosition>())
            foreach (var link in new[]
                     {
                         "/", "/کتاب", "https://example.test/books", new string('l', 500),
                         "  " + new string('l', 500) + "  "
                     })
                yield return new() { Link = link, Position = position };
        }

        public static IEnumerable<(BannerCommandInput Input, string Property)> InvalidInputs()
        {
            foreach (var link in new string?[]
                         { null, "", " ", "\t\r\n", new string('l', 501), "  " + new string('l', 501) + "  " })
                yield return (new() { Link = link }, "Link");
            yield return (new() { Position = (BannerPosition)(-1) }, "BannerPosition");
            yield return (new() { Position = (BannerPosition)int.MaxValue }, "BannerPosition");
        }
    }
}