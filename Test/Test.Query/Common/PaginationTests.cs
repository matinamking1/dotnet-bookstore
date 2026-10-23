using Common.Query;
using Common.Query.Dtos;
using Common.Query.Pagination;

namespace Test.Query.Common
{
    public class PaginationTests
    {
        [Theory]
        [InlineData(0, 10, 1, 0, 0, 0)]
        [InlineData(1, 10, 1, 1, 1, 1)]
        [InlineData(20, 10, 2, 2, 1, 2)]
        [InlineData(21, 10, 3, 3, 1, 3)]
        [InlineData(1000, 10, 50, 100, 46, 55)]
        [InlineData(1, 10, 100, 1, 1, 1)]
        [InlineData(int.MaxValue, 1, int.MaxValue, int.MaxValue, int.MaxValue - 4, int.MaxValue)]
        public void SetPagination_WhenValid_CalculatesMetadata(int total, int take, int page,
            int pages, int start, int end)
        {
            //Arrange
            var result = new TestResult();

            //Acct
            result.SetPagination(total, take, page);

            //Assert
            Assert.Equal(total, result.EntityCount);
            Assert.Equal(take, result.Take);
            Assert.Equal(page, result.CurrentPage);
            Assert.Equal(pages, result.PageCount);
            Assert.Equal(start, result.StartPage);
            Assert.Equal(end, result.EndPage);
            Assert.Empty(result.Data);
            Assert.NotNull(result.FilterParams);
        }

        [Theory]
        [InlineData(0, 10, 100, "page")]
        [InlineData(-1, 10, 100, "page")]
        [InlineData(1, 0, 100, "take")]
        [InlineData(1, -1, 100, "take")]
        [InlineData(1, 101, 100, "take")]
        [InlineData(int.MaxValue, 100, 100, "page")]
        [InlineData(1, 1, 0, "maximumTake")]
        [InlineData(1, 1, -1, "maximumTake")]
        public void CalculateOffset_WhenInvalid_IdentifiesArgument(int page, int take, int maximumTake,
            string parameter)
        {
            //Arrange

            //Acct
            Action action = () => PageRequest.CalculateOffset(page, take, maximumTake);

            //Assert
            Assert.Equal(parameter, Assert.Throws<ArgumentOutOfRangeException>(action).ParamName);
        }

        [Theory]
        [InlineData(1, 100, 100, 0)]
        [InlineData(2, 100, 100, 100)]
        [InlineData(2, int.MaxValue, int.MaxValue, int.MaxValue)]
        public void CalculateOffset_WhenWithinBounds_ReturnsOffset(int page, int take, int limit, int expected)
        {
            //Arrange

            //Acct
            var offset = PageRequest.CalculateOffset(page, take, limit);

            //Assert
            Assert.Equal(expected, offset);
        }

        [Theory]
        [InlineData(-1, 10, 1)]
        [InlineData(0, 0, 1)]
        [InlineData(0, 10, 0)]
        [InlineData(0, 100, int.MaxValue)]
        public void SetPagination_WhenInvalid_PreservesAllPreviousMetadata(int total, int take, int page)
        {
            //Arrange
            var result = new TestResult();
            result.SetPagination(200, 10, 7);
            var before = (result.EntityCount, result.CurrentPage, result.PageCount,
                result.StartPage, result.EndPage, result.Take);

            //Acct
            Action action = () => result.SetPagination(total, take, page);

            //Assert
            Assert.Throws<ArgumentOutOfRangeException>(action);
            Assert.Equal(before, (result.EntityCount, result.CurrentPage, result.PageCount,
                result.StartPage, result.EndPage, result.Take));
        }

        [Fact]
        public void Contracts_WhenInspected_HaveNoDatabaseOrDomainDependencies()
        {
            //Arrange
            var assembly = typeof(IQuery<>).Assembly;

            //Acct
            var references = assembly.GetReferencedAssemblies().Select(reference => reference.Name).ToArray();

            //Assert
            Assert.DoesNotContain(references, name => name != null && (name.Contains("EntityFrameworkCore") ||
                name.Contains("SqlClient") || name is "Dapper" or "Shop.Domain" or "Shop.Infrastructure" or
                    "Shop.Application" or "Microsoft.AspNetCore.Http"));
        }

        private sealed class TestParam : PaginationParameters { }
        private sealed class TestDto : BaseDto { }
        private sealed class TestResult : PagedFilterResult<TestDto, TestParam> { }
    }
}
