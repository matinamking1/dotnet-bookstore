using Common.Domain.Exceptions;
using Shop.Domain.Catalog.Books;

namespace Test.Domain.Domain.Catalog
{
    public class BookChildValidationTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Required_text_rejects_missing_values(string? value)
        {
            Assert.Throws<InvalidDomainException>(() => new BookSpecification(value!, "Value"));
            Assert.Throws<InvalidDomainException>(() => new BookSpecification("Key", value!));
            Assert.Throws<InvalidDomainException>(() => new BookImage(value!, 0));
        }

        [Fact]
        public void Text_is_trimmed_and_maximum_lengths_are_accepted()
        {
            var specification = new BookSpecification($" {new string('k', 50)} ", $" {new string('v', 100)} ");
            var image = new BookImage($" {new string('i', 100)} ", 0);

            Assert.Equal(new string('k', 50), specification.Key);
            Assert.Equal(new string('v', 100), specification.Value);
            Assert.Equal(new string('i', 100), image.ImageName);
            Assert.Equal(0, image.Sequence);
        }

        [Fact]
        public void Text_exceeding_maximum_lengths_is_rejected()
        {
            Assert.Throws<InvalidDomainException>(() => new BookSpecification(new string('k', 51), "Value"));
            Assert.Throws<InvalidDomainException>(() => new BookSpecification("Key", new string('v', 101)));
            Assert.Throws<InvalidDomainException>(() => new BookImage(new string('i', 101), 0));
        }

        [Fact]
        public void Image_sequence_must_not_be_negative()
        {
            Assert.Throws<InvalidDomainException>(() => new BookImage("image.jpg", -1));
        }
    }
}
