using Common.Query;
using Common.Query.Dtos;
using Common.Query.Pagination;

namespace Test.Query.Common
{
    public class PagedQueryTests
    {
        [Fact]
        public void Constructor_WhenParametersMissing_Throws()
        {
            //Arrange

            //Acct
            Action action = () => new TestQuery(null!);

            //Assert
            Assert.Throws<ArgumentNullException>(action);
        }

        [Fact]
        public void FilterParams_WhenAssignedNull_PreservesOriginalParameters()
        {
            //Arrange
            var parameters = new TestParameters();
            var query = new TestQuery(parameters);

            //Acct
            Action action = () => query.FilterParams = null!;

            //Assert
            Assert.Throws<ArgumentNullException>(action);
            Assert.Same(parameters, query.FilterParams);
        }

        [Fact]
        public void Result_WhenCollectionsOrParametersAssignedNull_PreservesExistingValues()
        {
            //Arrange
            var result = new TestResult();
            var data = result.Data;
            var parameters = result.FilterParams;

            //Acct
            Action setData = () => result.Data = null!;
            Action setParameters = () => result.FilterParams = null!;

            //Assert
            Assert.Throws<ArgumentNullException>(setData);
            Assert.Throws<ArgumentNullException>(setParameters);
            Assert.Same(data, result.Data);
            Assert.Same(parameters, result.FilterParams);
        }

        private sealed class TestParameters : PaginationParameters { }
        private sealed class TestDto : BaseDto { }
        private sealed class TestResult : PagedFilterResult<TestDto, TestParameters> { }
        private sealed class TestQuery : PagedQuery<TestResult, TestParameters>
        {
            public TestQuery(TestParameters parameters) : base(parameters) { }
        }
    }
}
