using Common.Query;
using Common.Query.Filter;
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
        public void Paging_metadata_is_pure_and_handles_empty_exact_and_out_of_range_pages(int total, int take, int page, int pages, int start, int end)
        {
            var result = new TestResult();
            result.GeneratePaging(total, take, page);
            Assert.Equal(total, result.EntityCount); Assert.Equal(take, result.Take); Assert.Equal(page, result.CurrentPage);
            Assert.Equal(pages, result.PageCount); Assert.Equal(start, result.StartPage); Assert.Equal(end, result.EndPage);
            Assert.Empty(result.Data); Assert.NotNull(result.FilterParams);
        }

        [Theory]
        [InlineData(0, 10)]
        [InlineData(-1, 10)]
        [InlineData(1, 0)]
        [InlineData(1, -1)]
        [InlineData(1, 101)]
        [InlineData(int.MaxValue, 100)]
        public void Paging_rejects_invalid_or_overflowing_offsets(int page, int take) =>
            Assert.Throws<ArgumentOutOfRangeException>(() => PageRequest.Validate(page, take));

        [Fact]
        public void Invalid_metadata_does_not_overwrite_previous_result()
        {
            var result = new TestResult(); result.GeneratePaging(20, 10, 1);
            Assert.Throws<ArgumentOutOfRangeException>(() => result.GeneratePaging(-1, 10, 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => result.GeneratePaging(0, 0, 1));
            Assert.Equal(20, result.EntityCount);
            Assert.Equal(0, PageRequest.Validate(1, 100));
            Assert.Equal(100, PageRequest.Validate(2, 100));
        }

        [Fact]
        public void Query_contracts_have_no_database_or_domain_dependencies()
        {
            var references = typeof(IQuery<>).Assembly.GetReferencedAssemblies().Select(x => x.Name).ToArray();
            Assert.DoesNotContain(references, x => x != null && (x.Contains("EntityFrameworkCore") || x.Contains("SqlClient") || x is "Dapper" or "Shop.Domain" or "Microsoft.AspNetCore.Http"));
        }

        private sealed class TestParam : AbstractFilterParam { }
        private sealed class TestDto : AbstractDto { }
        private sealed class TestResult : AbstractFilter<TestDto, TestParam> { }
    }
}
