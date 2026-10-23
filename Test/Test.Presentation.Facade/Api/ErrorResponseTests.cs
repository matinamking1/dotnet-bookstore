using System.Net;
using Common.Domain.Exceptions;
using Common.Query.Pagination;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;
using Shop.Presentation.Facade.Catalog.Authors;
using Shop.Query.Catalog.Authors.Index.DTOs;

namespace Test.Presentation.Facade.Api
{
    public sealed class ErrorResponseTests
    {
        [Theory]
        [InlineData(400)]
        [InlineData(409)]
        [InlineData(500)]
        public async Task Endpoint_WhenOperationFails_ReturnsSafeStatusWithoutExceptionDetails(int expected)
        {
            //Arrange
            const string privateDetail = "internal-detail-must-not-be-returned";
            Exception error = expected switch
            {
                400 => new InvalidDomainException(privateDetail),
                409 => new DbUpdateConcurrencyException(privateDetail),
                _ => new InvalidOperationException(privateDetail)
            };
            await using var root = new ApiFactory();
            await using var factory = root.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IAuthorFacade>();
                var authors = Substitute.For<IAuthorFacade>();
                authors.GetAuthorsAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<string?>(), Arg.Any<CancellationToken>())
                    .Returns(Task.FromException<PagedResult<AuthorSummaryDto>>(error));
                services.AddSingleton(authors);
            }));
            using var client = factory.CreateClient(new() { BaseAddress = new Uri("https://localhost"), AllowAutoRedirect = false });

            //Acct
            var response = await client.GetAsync("/api/v1/authors");
            var body = await response.Content.ReadAsStringAsync();

            //Assert
            Assert.Equal(expected, (int)response.StatusCode);
            Assert.DoesNotContain(privateDetail, body);
            Assert.Contains("traceId", body);
        }
    }
}
