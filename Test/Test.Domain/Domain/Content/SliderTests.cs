using Common.Domain;
using Common.Domain.Exceptions;
using FluentAssertions;
using Shop.Domain.Content;
using Test.Domain.Domain.Content.Builder;

namespace Test.Domain.Domain.Content
{
    public class SliderTests
    {
        [Fact]
        public void Constructor_ShouldCreateSlider_WithTrimmedValues()
        {
            //Arrange
            var builder = new SliderBuilder().SetTitle("  کتاب‌های تازه  ")
                .SetLink("  /books/new  ").SetImageName("  new-books.jpg  ");

            //Acct
            var slider = builder.Build();

            //Assert
            slider.Title.Should().Be("کتاب‌های تازه");
            slider.Link.Should().Be("/books/new");
            slider.ImageName.Should().Be("new-books.jpg");
            slider.Id.Should().Be(0);
        }

        [Theory]
        [InlineData(false, 1, 1, 1)]
        [InlineData(false, 120, 500, 120)]
        [InlineData(true, 1, 1, 1)]
        [InlineData(true, 120, 500, 120)]
        public void Slider_ShouldAcceptBoundaryTextLengthsAfterTrimming(bool edit,
            int titleLength, int linkLength, int imageLength)
        {
            //Arrange
            var title = new string('t', titleLength);
            var link = new string('l', linkLength);
            var image = new string('i', imageLength);
            var slider = new SliderBuilder().Build();

            //Acct
            if (edit)
                slider.Edit($"  {title}  ", $"  {link}  ", $"  {image}  ");
            else
                slider = new SliderBuilder().SetTitle($"  {title}  ").SetLink($"  {link}  ")
                    .SetImageName($"  {image}  ").Build();

            //Assert
            slider.Title.Should().Be(title);
            slider.Link.Should().Be(link);
            slider.ImageName.Should().Be(image);
        }

        public static IEnumerable<object?[]> InvalidDetails()
        {
            foreach (var edit in new[] { false, true })
            foreach (var field in new[] { "Title", "Link", "ImageName" })
            foreach (var value in new[]
                     {
                         null, "", "   ", "\t\r\n",
                         new string('x', field == "Link" ? 501 : 121)
                     })
                yield return new object?[] { edit, field, value };
        }

        [Theory]
        [MemberData(nameof(InvalidDetails))]
        public void Slider_ShouldRejectInvalidDetails_AndPreserveExistingState(bool edit, string field, string? value)
        {
            //Arrange
            var slider = ExistingSlider();
            var createdAt = slider.CreatedAt;
            var title = field == "Title" ? value : "Updated title";
            var link = field == "Link" ? value : "/updated";
            var image = field == "ImageName" ? value : "updated.jpg";

            //Acct
            // Null deliberately exercises the runtime domain guards.
            Action act = edit
                ? () => slider.Edit(title!, link!, image!)
                : () => new SliderBuilder().SetTitle(title!).SetLink(link!).SetImageName(image!).Build();

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
            AssertOriginalSlider(slider, createdAt);
        }

        [Fact]
        public void Edit_ShouldUpdateAllDetails_AndPreserveIdentityAndCreationTime()
        {
            //Arrange
            var slider = ExistingSlider();
            var createdAt = slider.CreatedAt;

            //Acct
            slider.Edit("  Updated title  ", "  /updated  ", "  updated.jpg  ");

            //Assert
            slider.Title.Should().Be("Updated title");
            slider.Link.Should().Be("/updated");
            slider.ImageName.Should().Be("updated.jpg");
            slider.Id.Should().Be(42);
            slider.CreatedAt.Should().Be(createdAt);
        }

        [Fact]
        public void Edit_ShouldAllowUnchangedDetails()
        {
            //Arrange
            var slider = ExistingSlider();
            var createdAt = slider.CreatedAt;

            //Acct
            slider.Edit(slider.Title, slider.Link, slider.ImageName);

            //Assert
            AssertOriginalSlider(slider, createdAt);
        }

        [Fact]
        public void Edit_ShouldPreserveInternalWhitespaceAndCase()
        {
            //Arrange
            var slider = ExistingSlider();

            //Acct
            slider.Edit("  New  Books  ", "  /Books/New  ", "  New-Books.JPG  ");

            //Assert
            slider.Title.Should().Be("New  Books");
            slider.Link.Should().Be("/Books/New");
            slider.ImageName.Should().Be("New-Books.JPG");
        }

        [Fact]
        public void Edit_ShouldAllowSuccessfulUpdate_AfterRejectedAttempt()
        {
            //Arrange
            var slider = ExistingSlider();
            var createdAt = slider.CreatedAt;
            Action invalidEdit = () => slider.Edit("Updated", "/updated", new string('i', 121));

            //Acct
            var error = Record.Exception(invalidEdit);

            //Assert
            error.Should().BeOfType<InvalidDomainException>();
            AssertOriginalSlider(slider, createdAt);

            //Acct
            slider.Edit("Recovered", "/recovered", "recovered.jpg");

            //Assert
            slider.Title.Should().Be("Recovered");
            slider.Link.Should().Be("/recovered");
            slider.ImageName.Should().Be("recovered.jpg");
            slider.Id.Should().Be(42);
            slider.CreatedAt.Should().Be(createdAt);
        }

        private static Slider ExistingSlider()
        {
            var slider = new SliderBuilder().Build();
            var property = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id));
            Assert.NotNull(property);
            property.SetValue(slider, 42L);
            return slider;
        }

        private static void AssertOriginalSlider(Slider slider, DateTime createdAt)
        {
            slider.Title.Should().Be("Test Slider");
            slider.Link.Should().Be("/books");
            slider.ImageName.Should().Be("slider.jpg");
            slider.Id.Should().Be(42);
            slider.CreatedAt.Should().Be(createdAt);
        }
    }
}