using Common.Domain.Exceptions;
using FluentAssertions;
using Test.Domain.Domain.Catalog.Books.Builder;

namespace Test.Domain.Domain.Catalog.Books
{
    public class BookImageTests
    {
        [Fact]
        public void Build_ShouldCreateImage_WithValidDefaultsAndUnassignedIdentity()
        {
            //Arrange

            //Acct
            var image = new BookImage().Build();

            //Assert
            image.ImageName.Should().Be("gallery.jpg");
            image.Sequence.Should().Be(0);
            image.Id.Should().Be(0);
            image.BookId.Should().Be(0);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(int.MaxValue)]
        public void Build_ShouldUseConfiguredNameAndNonNegativeSequence(int sequence)
        {
            //Arrange
            var builder = new BookImage().SetImageName("  book-image.jpg  ").SetSequence(sequence);

            //Acct
            var image = builder.Build();

            //Assert
            image.ImageName.Should().Be("book-image.jpg");
            image.Sequence.Should().Be(sequence);
        }

        [Fact]
        public void Build_ShouldAcceptMaximumNameLength_AfterTrimming()
        {
            //Arrange
            var name = new string('i', 100);

            //Acct
            var image = new BookImage().SetImageName($"  {name}  ").Build();

            //Assert
            image.ImageName.Should().Be(name);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("\t\r\n")]
        public void Build_ShouldPropagateDomainException_WhenNameIsMissing(string? name)
        {
            //Arrange
            // Intentionally pass null to exercise the domain's runtime guard.
            var builder = new BookImage().SetImageName(name!);

            //Acct
            Action act = () => builder.Build();

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
        }

        [Fact]
        public void Build_ShouldPropagateDomainException_WhenNameExceedsMaximumLength()
        {
            //Arrange
            var builder = new BookImage().SetImageName(new string('i', 101));

            //Acct
            Action act = () => builder.Build();

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public void Build_ShouldPropagateDomainException_WhenSequenceIsNegative(int sequence)
        {
            //Arrange
            var builder = new BookImage().SetSequence(sequence);

            //Acct
            Action act = () => builder.Build();

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
        }

        [Fact]
        public void Build_ShouldCreateIndependentImages_WhenBuilderIsReused()
        {
            //Arrange
            var builder = new BookImage().SetImageName("first.jpg").SetSequence(1);

            //Acct
            var first = builder.Build();
            var second = builder.Build();

            var third = builder.SetImageName("third.jpg").SetSequence(3).Build();

            //Assert
            second.Should().NotBeSameAs(first);
            second.ImageName.Should().Be("first.jpg");
            second.Sequence.Should().Be(1);
            first.ImageName.Should().Be("first.jpg");
            first.Sequence.Should().Be(1);
            third.ImageName.Should().Be("third.jpg");
            third.Sequence.Should().Be(3);
        }

        [Fact]
        public void Builders_ShouldKeepTheirConfigurationIndependent()
        {
            //Arrange
            var customized = new BookImage().SetImageName("custom.jpg").SetSequence(4);

            //Acct
            var defaults = new BookImage().Build();
            var custom = customized.Build();

            //Assert
            defaults.ImageName.Should().Be("gallery.jpg");
            defaults.Sequence.Should().Be(0);
            custom.ImageName.Should().Be("custom.jpg");
            custom.Sequence.Should().Be(4);
        }

        [Fact]
        public void Build_ShouldSucceedAfterInvalidConfigurationIsCorrected()
        {
            //Arrange
            var builder = new BookImage().SetSequence(-1);

            //Acct
            Action invalidBuild = () => builder.Build();

            //Assert
            invalidBuild.Should().ThrowExactly<InvalidDomainException>();

            //Acct
            var image = builder.SetSequence(0).Build();

            //Assert
            image.Sequence.Should().Be(0);
            image.ImageName.Should().Be("gallery.jpg");
        }
    }
}