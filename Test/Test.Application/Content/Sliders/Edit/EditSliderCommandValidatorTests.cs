using Common.Application.Files;
using FluentAssertions;
using FluentValidation.TestHelper;
using NSubstitute;
using Shop.Application.Content.Sliders.Edit;
using Test.Application.Content.Sliders.Support;

namespace Test.Application.Content.Sliders.Edit
{
    public class EditSliderCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands() => SliderCommandInput.ValidInputs()
            .Select(input => new object[] { input.Edit(Substitute.For<IUploadedFile>()) });

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var (input, property) in SliderCommandInput.InvalidInputs())
                yield return new object[] { input.Edit(Substitute.For<IUploadedFile>()), property };
            foreach (var id in new[] { 0L, -1L, long.MinValue })
                yield return new object[] { new SliderCommandInput { Id = id }.Edit(null), "SliderId" };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public async Task Validate_WhenCommandIsValid_HasNoErrors(EditSliderCommand command)
        {
            //Arrange
            var context = new SliderCommandTestContext();
            var validator = new EditSliderCommandValidator(context.Content);

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public async Task Validate_WhenPropertyIsInvalid_ReportsOnlyThatProperty(EditSliderCommand command,
            string property)
        {
            //Arrange
            var context = new SliderCommandTestContext();
            var validator = new EditSliderCommandValidator(context.Content);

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
            var context = new SliderCommandTestContext();
            using var source = new CancellationTokenSource();
            context.Content.IsImageAsync(context.Image, source.Token).Returns(false);
            var validator = new EditSliderCommandValidator(context.Content);

            //Acct
            var result = await validator.TestValidateAsync(context.Edit(), cancellationToken: source.Token);

            //Assert
            result.ShouldHaveValidationErrorFor(command => command.ImageName).Only();
            await context.Content.Received(1).IsImageAsync(context.Image, source.Token);
        }

        [Fact]
        public async Task Validate_WhenTextHasSurroundingWhitespace_DoesNotMutateCommand()
        {
            //Arrange
            var context = new SliderCommandTestContext();
            var validator = new EditSliderCommandValidator(context.Content);
            var command = new SliderCommandInput { Title = "  Title  ", Link = "  /books  " }.Edit(context.Image);

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            command.Link.Should().Be("  /books  ");
            command.Title.Should().Be("  Title  ");
        }

        [Fact]
        public async Task Validate_WhenMultiplePropertiesAreInvalid_ReportsAllErrors()
        {
            //Arrange
            var context = new SliderCommandTestContext();
            var validator = new EditSliderCommandValidator(context.Content);
            var command = new SliderCommandInput
                { Id = 0, Link = " ", Title = " " }.Edit(null);

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Distinct().Should()
                .BeEquivalentTo("SliderId", "Link", "Title");
        }

        [Fact]
        public async Task Validate_WhenImageIsOmitted_HasNoErrorsAndDoesNotValidateContent()
        {
            //Arrange
            var context = new SliderCommandTestContext();
            var validator = new EditSliderCommandValidator(context.Content);

            //Acct
            var result = await validator.TestValidateAsync(context.Edit(false));

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
            context.Content.ReceivedCalls().Should().BeEmpty();
        }

        [Theory]
        [InlineData(1L)]
        [InlineData(long.MaxValue)]
        public async Task Validate_WhenSliderIdIsPositive_HasNoErrors(long id)
        {
            //Arrange
            var context = new SliderCommandTestContext();
            var validator = new EditSliderCommandValidator(context.Content);
            var command = new SliderCommandInput { Id = id }.Edit(null);

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}