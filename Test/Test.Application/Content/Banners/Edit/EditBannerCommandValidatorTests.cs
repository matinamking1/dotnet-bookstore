using Common.Application.Files;
using FluentAssertions;
using FluentValidation.TestHelper;
using NSubstitute;
using Shop.Application.Content.Banners.Edit;
using Test.Application.Content.Banners.Support;

namespace Test.Application.Content.Banners.Edit
{
    public class EditBannerCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands() => BannerCommandInput.ValidInputs()
            .Select(input => new object[] { input.Edit(Substitute.For<IUploadedFile>()) });

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var (input, property) in BannerCommandInput.InvalidInputs())
                yield return new object[] { input.Edit(Substitute.For<IUploadedFile>()), property };
            foreach (var id in new[] { 0L, -1L, long.MinValue })
                yield return new object[] { new BannerCommandInput { Id = id }.Edit(null), "BannerId" };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public async Task Validate_WhenCommandIsValid_HasNoErrors(EditBannerCommand command)
        {
            //Arrange
            var context = new BannerCommandTestContext();
            var validator = new EditBannerCommandValidator(context.Content);

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public async Task Validate_WhenPropertyIsInvalid_ReportsOnlyThatProperty(EditBannerCommand command,
            string property)
        {
            //Arrange
            var context = new BannerCommandTestContext();
            var validator = new EditBannerCommandValidator(context.Content);

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldHaveValidationErrorFor(property).Only();
            result.Errors.Should().OnlyContain(error => !string.IsNullOrWhiteSpace(error.ErrorMessage));
        }

        [Fact]
        public async Task Validate_WhenImageContentIsInvalid_ReportsImageErrorAndPassesToken()
        {
            //Arrange
            var context = new BannerCommandTestContext();
            using var source = new CancellationTokenSource();
            context.Content.IsImageAsync(context.Image, source.Token).Returns(false);
            var validator = new EditBannerCommandValidator(context.Content);

            //Acct
            var result = await validator.TestValidateAsync(context.Edit(), cancellationToken: source.Token);

            //Assert
            result.ShouldHaveValidationErrorFor(command => command.ImageName).Only();
            await context.Content.Received(1).IsImageAsync(context.Image, source.Token);
        }

        [Fact]
        public async Task Validate_WhenLinkHasSurroundingWhitespace_DoesNotMutateCommand()
        {
            //Arrange
            var context = new BannerCommandTestContext();
            var validator = new EditBannerCommandValidator(context.Content);
            var command = new BannerCommandInput { Link = "  /books  " }.Edit(context.Image);

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            command.Link.Should().Be("  /books  ");
        }

        [Fact]
        public async Task Validate_WhenMultiplePropertiesAreInvalid_ReportsAllErrors()
        {
            //Arrange
            var context = new BannerCommandTestContext();
            var validator = new EditBannerCommandValidator(context.Content);
            var command = new BannerCommandInput
                { Id = 0, Link = " ", Position = (Shop.Domain.Content.Enums.BannerPosition)(-1) }.Edit(null);

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Distinct().Should()
                .BeEquivalentTo("BannerId", "Link", "BannerPosition");
        }

        [Fact]
        public async Task Validate_WhenImageIsOmitted_HasNoErrorsAndDoesNotValidateContent()
        {
            //Arrange
            var context = new BannerCommandTestContext();
            var validator = new EditBannerCommandValidator(context.Content);

            //Acct
            var result = await validator.TestValidateAsync(context.Edit(false));

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            context.Content.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData(1L)]
        [InlineData(long.MaxValue)]
        public async Task Validate_WhenBannerIdIsPositive_HasNoErrors(long id)
        {
            //Arrange
            var context = new BannerCommandTestContext();
            var validator = new EditBannerCommandValidator(context.Content);
            var command = new BannerCommandInput { Id = id }.Edit(null);

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}