using Common.Application.Files;
using FluentAssertions;
using FluentValidation.TestHelper;
using NSubstitute;
using Shop.Application.Content.Sliders.Create;
using Test.Application.Content.Sliders.Support;

namespace Test.Application.Content.Sliders.Create
{
    public class CreateSliderCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands() => SliderCommandInput.ValidInputs()
            .Select(input => new object[] { input.Create(Substitute.For<IUploadedFile>()) });

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var (input, property) in SliderCommandInput.InvalidInputs())
                yield return new object[] { input.Create(Substitute.For<IUploadedFile>()), property };
            yield return new object[] { new SliderCommandInput().Create(null), "ImageName" };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public async Task Validate_WhenCommandIsValid_HasNoErrors(CreateSliderCommand command)
        {
            //Arrange
            var context = new SliderCommandTestContext();
            var validator = new CreateSliderCommandValidator(context.Content);

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public async Task Validate_WhenPropertyIsInvalid_ReportsOnlyThatProperty(CreateSliderCommand command,
            string property)
        {
            //Arrange
            var context = new SliderCommandTestContext();
            var validator = new CreateSliderCommandValidator(context.Content);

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
            var validator = new CreateSliderCommandValidator(context.Content);

            //Acct
            var result = await validator.TestValidateAsync(context.Create(), cancellationToken: source.Token);

            //Assert
            result.ShouldHaveValidationErrorFor(command => command.ImageName).Only();
            await context.Content.Received(1).IsImageAsync(context.Image, source.Token);
        }

        [Fact]
        public async Task Validate_WhenTextHasSurroundingWhitespace_DoesNotMutateCommand()
        {
            //Arrange
            var context = new SliderCommandTestContext();
            var validator = new CreateSliderCommandValidator(context.Content);
            var command = new SliderCommandInput { Title = "  Title  ", Link = "  /books  " }.Create(context.Image);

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
            var validator = new CreateSliderCommandValidator(context.Content);
            var command = new SliderCommandInput
                { Id = 0, Link = " ", Title = " " }.Create(null);

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.Errors.Select(error => error.PropertyName).Distinct().Should()
                .BeEquivalentTo("Link", "Title", "ImageName");
        }
    }
}