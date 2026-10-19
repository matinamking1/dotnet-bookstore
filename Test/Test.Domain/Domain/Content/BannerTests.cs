using Common.Domain;
using Common.Domain.Exceptions;
using FluentAssertions;
using Shop.Domain.Content;
using Shop.Domain.Content.Enums;
using Test.Domain.Domain.Content.Builder;

namespace Test.Domain.Domain.Content
{
    public class BannerTests
    {
        [Theory]
        [InlineData(BannerPosition.زیر_اسلایدر)]
        [InlineData(BannerPosition.سمت_راست_اسلایدر)]
        public void Constructor_ShouldCreateBanner_WithTrimmedValuesAndDefinedPosition(BannerPosition position)
        {
            //Arrange
            var builder = new BannerBuilder().SetLink("  /books  ").SetImageName("  banner.jpg  ")
                .SetBannerPosition(position);

            //Acct
            var banner = builder.Build();

            //Assert
            banner.Link.Should().Be("/books");
            banner.ImageName.Should().Be("banner.jpg");
            banner.BannerPosition.Should().Be(position);
            banner.Id.Should().Be(0);
        }

        [Theory]
        [InlineData(false, 1, 1)]
        [InlineData(false, 500, 120)]
        [InlineData(true, 1, 1)]
        [InlineData(true, 500, 120)]
        public void Banner_ShouldAcceptBoundaryTextLengthsAfterTrimming(bool edit, int linkLength, int imageLength)
        {
            //Arrange
            var link = new string('l', linkLength);
            var image = new string('i', imageLength);
            var banner = new BannerBuilder().Build();

            //Acct
            if (edit)
                banner.Edit($"  {link}  ", $"  {image}  ", BannerPosition.سمت_راست_اسلایدر);
            else
                banner = new BannerBuilder().SetLink($"  {link}  ").SetImageName($"  {image}  ")
                    .SetBannerPosition(BannerPosition.سمت_راست_اسلایدر).Build();

            //Assert
            banner.Link.Should().Be(link);
            banner.ImageName.Should().Be(image);
            banner.BannerPosition.Should().Be(BannerPosition.سمت_راست_اسلایدر);
        }

        public static IEnumerable<object[]> InvalidDetails()
        {
            foreach (var edit in new[] { false, true })
            foreach (var invalid in new[]
                     {
                         "NullLink", "EmptyLink", "BlankLink", "LongLink",
                         "NullImage", "EmptyImage", "BlankImage", "LongImage", "NegativePosition", "UndefinedPosition"
                     })
                yield return new object[] { edit, invalid };
        }

        [Theory]
        [MemberData(nameof(InvalidDetails))]
        public void Banner_ShouldRejectInvalidDetails_AndPreserveExistingState(bool edit, string invalid)
        {
            //Arrange
            var banner = ExistingBanner();
            var createdAt = banner.CreatedAt;
            var link = invalid switch
            {
                "NullLink" => null, "EmptyLink" => "", "BlankLink" => " \t\r\n ",
                "LongLink" => new string('l', 501), _ => "/updated"
            };
            var image = invalid switch
            {
                "NullImage" => null, "EmptyImage" => "", "BlankImage" => " \t\r\n ",
                "LongImage" => new string('i', 121), _ => "updated.jpg"
            };
            var position = invalid switch
            {
                "NegativePosition" => (BannerPosition)(-1),
                "UndefinedPosition" => (BannerPosition)int.MaxValue,
                _ => BannerPosition.سمت_راست_اسلایدر
            };

            //Acct
            // Null inputs deliberately exercise runtime domain guards.
            Action act = edit
                ? () => banner.Edit(link!, image!, position)
                : () => new BannerBuilder().SetLink(link!).SetImageName(image!).SetBannerPosition(position).Build();

            //Assert
            act.Should().ThrowExactly<InvalidDomainException>();
            banner.Link.Should().Be("/books");
            banner.ImageName.Should().Be("banner.jpg");
            banner.BannerPosition.Should().Be(BannerPosition.زیر_اسلایدر);
            banner.Id.Should().Be(42);
            banner.CreatedAt.Should().Be(createdAt);
        }

        [Theory]
        [InlineData(BannerPosition.زیر_اسلایدر, BannerPosition.زیر_اسلایدر)]
        [InlineData(BannerPosition.زیر_اسلایدر, BannerPosition.سمت_راست_اسلایدر)]
        [InlineData(BannerPosition.سمت_راست_اسلایدر, BannerPosition.زیر_اسلایدر)]
        [InlineData(BannerPosition.سمت_راست_اسلایدر, BannerPosition.سمت_راست_اسلایدر)]
        public void Edit_ShouldUpdateAllDetails_AndPreserveIdentity(BannerPosition original, BannerPosition target)
        {
            //Arrange
            var banner = ExistingBanner();
            banner.Edit(banner.Link, banner.ImageName, original);
            var createdAt = banner.CreatedAt;

            //Acct
            banner.Edit("  /updated  ", "  updated.jpg  ", target);

            //Assert
            banner.Link.Should().Be("/updated");
            banner.ImageName.Should().Be("updated.jpg");
            banner.BannerPosition.Should().Be(target);
            banner.Id.Should().Be(42);
            banner.CreatedAt.Should().Be(createdAt);
        }

        [Fact]
        public void Edit_ShouldAllowUnchangedDetails()
        {
            //Arrange
            var banner = ExistingBanner();
            var createdAt = banner.CreatedAt;

            //Acct
            banner.Edit(banner.Link, banner.ImageName, banner.BannerPosition);

            //Assert
            banner.Link.Should().Be("/books");
            banner.ImageName.Should().Be("banner.jpg");
            banner.BannerPosition.Should().Be(BannerPosition.زیر_اسلایدر);
            banner.Id.Should().Be(42);
            banner.CreatedAt.Should().Be(createdAt);
        }

        [Fact]
        public void Edit_ShouldAllowSuccessfulUpdate_AfterRejectedAttempt()
        {
            //Arrange
            var banner = ExistingBanner();
            Action invalidEdit = () => banner.Edit("/invalid", "invalid.jpg", (BannerPosition)(-1));

            //Acct
            var error = Record.Exception(invalidEdit);

            //Assert
            error.Should().BeOfType<InvalidDomainException>();
            banner.Link.Should().Be("/books");
            banner.ImageName.Should().Be("banner.jpg");
            banner.BannerPosition.Should().Be(BannerPosition.زیر_اسلایدر);

            //Acct
            banner.Edit("/recovered", "recovered.jpg", BannerPosition.سمت_راست_اسلایدر);

            //Assert
            banner.Link.Should().Be("/recovered");
            banner.ImageName.Should().Be("recovered.jpg");
            banner.BannerPosition.Should().Be(BannerPosition.سمت_راست_اسلایدر);
        }

        private static Banner ExistingBanner()
        {
            var banner = new BannerBuilder().Build();
            var property = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id));
            Assert.NotNull(property);
            property.SetValue(banner, 42L);
            return banner;
        }
    }
}