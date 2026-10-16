using Common.Application;
using Common.Application.Pagination;
using Common.Application.Files;
using Common.Application.Validation;
using FluentValidation;

namespace Test.Application.Common
{
    public class SharedUtilityTests
    {
        [Theory]
        [InlineData(OperationResultStatus.Success)]
        [InlineData((OperationResultStatus)999)]
        public void Error_factory_cannot_report_success_or_an_undefined_status(OperationResultStatus status)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => OperationResult.Error("failure", status));
            Assert.Equal(OperationResultStatus.NotFound, OperationResult.Error("missing", OperationResultStatus.NotFound).Status);
        }

        [Theory]
        [InlineData("photo.JPG", true)]
        [InlineData("script.svg", false)]
        [InlineData("photo.png.exe", false)]
        [InlineData(null, false)]
        public void Image_name_policy_checks_metadata_without_reading_a_file(string? name, bool allowed)
        {
            Assert.Equal(allowed, ImageFileNamePolicy.Allows(name));
        }

        [Fact]
        public void Uninitialized_results_are_failures_and_empty_pagination_is_consistent()
        {
            Assert.Equal(OperationResultStatus.Error, new OperationResult().Status);
            Assert.Equal(OperationResultStatus.Error, new OperationResult<int>().Status);
            var pagination = new PaginationMetadata();
            pagination.GeneratePaging(0, 10, int.MaxValue);
            Assert.Equal(0, pagination.PageCount);
            Assert.Equal(0, pagination.StartPage);
            Assert.Equal(0, pagination.EndPage);
            Assert.Equal(1, pagination.CurrentPage);
        }

        [Fact]
        public void Failed_generic_results_have_no_data_and_have_a_message()
        {
            var missing = OperationResult<string>.NotFound();
            Assert.Null(missing.Data);
            Assert.Equal(OperationResultStatus.NotFound, missing.Status);
            Assert.False(string.IsNullOrWhiteSpace(missing.Message));
            Assert.Null(OperationResult<string>.Error().Data);
            Assert.Equal("value", OperationResult<string>.Success("value").Data);
        }

        [Theory]
        [InlineData("09123456789", true)]
        [InlineData("abcdefghijk", false)]
        [InlineData("08123456789", false)]
        [InlineData(null, false)]
        public void Phone_validation_matches_domain_format(string? phone, bool valid)
        {
            // Validate a containing object to allow a null property value.
            var wrapper = new InlineValidator<Phone>();
            wrapper.RuleFor(x => x.Value).ValidPhoneNumber();
            Assert.Equal(valid, wrapper.Validate(new Phone(phone!)).IsValid);
        }
        private sealed record Phone(string Value);

        [Fact]
        public void Paging_rejects_invalid_arguments_and_avoids_overflow()
        {
            var paging = new PaginationMetadata();
            var data = 1;
            Assert.Throws<ArgumentOutOfRangeException>(() => paging.GeneratePaging(data, 0, 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => paging.GeneratePaging(data, 1, 0));
            paging.GeneratePaging(data, 1, int.MaxValue);
            Assert.Equal(1, paging.EndPage);
            Assert.Equal(1, paging.EntityCount);
        }
    }
}
