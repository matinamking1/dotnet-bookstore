using FluentAssertions;
using FluentValidation.TestHelper;
using Shop.Application.Catalog.Reviews.ChangeStatus;
using Shop.Domain.Catalog.Reviews.Enums;

namespace Test.Application.Catalog.Reviews.ChangeStatus
{
    public class ChangeCommentStatusCommandValidatorTests
    {
        public static IEnumerable<object[]> ValidCommands() => Enum.GetValues<CommentStatus>()
            .Select(status => new object[] { new ChangeCommentStatusCommand(84, status) });

        public static IEnumerable<object[]> InvalidCommands()
        {
            foreach (var id in new[] { 0L, -1L, long.MinValue })
                yield return new object[] { new ChangeCommentStatusCommand(id, CommentStatus.Accepted), "Id" };
            foreach (var status in new[] { (CommentStatus)(-1), (CommentStatus)int.MaxValue })
                yield return new object[] { new ChangeCommentStatusCommand(84, status), "CommentStatus" };
        }

        [Theory]
        [MemberData(nameof(ValidCommands))]
        public async Task Validate_WhenStatusIsDefined_HasNoErrors(ChangeCommentStatusCommand command)
        {
            //Arrange
            var validator = new ChangeCommentStatusCommandValidator();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [MemberData(nameof(InvalidCommands))]
        public async Task Validate_WhenInputIsInvalid_ReportsOnlyThatProperty(ChangeCommentStatusCommand command,
            string property)
        {
            //Arrange
            var validator = new ChangeCommentStatusCommandValidator();

            //Acct
            var result = await validator.TestValidateAsync(command);

            //Assert
            result.ShouldHaveValidationErrorFor(property).Only();
        }

        [Theory]
        [InlineData(1L)]
        [InlineData(long.MaxValue)]
        public async Task Validate_WhenIdIsPositive_HasNoErrors(long id)
        {
            //Arrange
            var validator = new ChangeCommentStatusCommandValidator();

            //Acct
            var result = await validator.TestValidateAsync(new ChangeCommentStatusCommand(id, CommentStatus.Pending));

            //Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public async Task Validate_WhenIdAndStatusAreInvalid_ReportsBothErrors()
        {
            //Arrange
            var validator = new ChangeCommentStatusCommandValidator();

            //Acct
            var result = await validator.TestValidateAsync(new ChangeCommentStatusCommand(0, (CommentStatus)(-1)));

            //Assert
            result.Errors.Select(error => error.PropertyName).Should().BeEquivalentTo("Id", "CommentStatus");
        }
    }
}