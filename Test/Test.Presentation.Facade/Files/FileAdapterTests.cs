using Common.Application.Files;
using Microsoft.AspNetCore.Http;
using Shop.Presentation.Facade.Email;
using Shop.Presentation.Facade.Files;
using Shop.Presentation.Facade.Validation.Files;

namespace Test.Presentation.Facade.Files
{
    public class FileAdapterTests
    {
        [Fact]
        public async Task Http_adapter_preserves_metadata_and_content_as_an_application_contract()
        {
            using var stream = new MemoryStream(new byte[] { 1, 2, 3 });
            IUploadedFile adapter = new FormFileAdapter(new FormFile(stream, 0, 3, "upload", "photo.PNG"));
            Assert.Equal("photo.PNG", adapter.FileName);
            Assert.Equal(3, adapter.Length);
            using var copy = new MemoryStream();
            await using var input = adapter.OpenReadStream();
            await input.CopyToAsync(copy);
            Assert.Equal(new byte[] { 1, 2, 3 }, copy.ToArray());
        }

        [Fact]
        public void Http_metadata_validation_checks_exact_size_and_extension()
        {
            using var stream = new MemoryStream();
            var oversized = new FormFile(stream, 0, 1024 * 1024 + 1L, "file", "photo.PNG");
            var valid = new FormFile(stream, 0, 1024 * 1024L, "file", "photo.PNG");
            Assert.False(new MaximumFileSizeAttribute(1).IsValid(oversized));
            Assert.True(new MaximumFileSizeAttribute(1).IsValid(valid));
            Assert.True(new FileExtensionAttribute("png").IsValid(valid));
            Assert.True(new FileExtensionAttribute(".PNG").IsValid(valid));
            Assert.True(new ImageFileNameAttribute().IsValid(valid));
            Assert.False(new ImageFileNameAttribute().IsValid(new FormFile(stream, 0, 1, "file", "script.svg")));
        }

        [Fact]
        public void Email_template_encodes_untrusted_text_and_does_not_include_unrelated_branding()
        {
            var html = "<script>alert(1)</script>".BuildView();
            Assert.DoesNotContain("<script>", html);
            Assert.Contains("&lt;script&gt;", html);
            Assert.DoesNotContain("teknogram", html, StringComparison.OrdinalIgnoreCase);
        }
    }
}
