using Common.Application;
using Common.Application.Validation;
using Common.Domain;
using FluentAssertions;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Shop.Application;
using Shop.Application.Catalog.Authors.Create;
using Shop.Domain.Catalog.Authors;
using Shop.Domain.Catalog.Authors.Repository;
using Shop.Domain.Catalog.Authors.Services;

namespace Test.Application.Catalog.Authors.Create
{
    public class CreateAuthorCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(CreateAuthorCommandValidatorTests.ValidCommands),
            MemberType = typeof(CreateAuthorCommandValidatorTests))]
        public async Task Send_WhenCommandPassesValidation_PersistsAuthorAndReturnsId(CreateAuthorCommand command)
        {
            //Arrange
            var authors = Substitute.For<IAuthorRepository>();
            var service = Substitute.For<IAuthorDomainService>();
            using var source = new CancellationTokenSource();
            Author? added = null;
            authors.AddAsync(Arg.Do<Author>(author => added = author), source.Token).Returns(Task.CompletedTask);
            authors.Save(source.Token).Returns(_ =>
            {
                var author = added ?? throw new InvalidOperationException("No author was added.");
                var property = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))
                               ?? throw new InvalidOperationException("Entity identity is missing.");
                property.SetValue(author, 42L);
                return Task.FromResult(1L);
            });
            using var provider = CreateProvider(authors, service);
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            result.Data.Should().Be(42L);
            await authors.Received(1).AddAsync(Arg.Any<Author>(), source.Token);
            await authors.Received(1).Save(source.Token);
            scope.ServiceProvider.GetServices<IValidator<CreateAuthorCommand>>()
                .Should().ContainSingle(validator => validator is CreateAuthorCommandValidator);
        }

        [Theory]
        [MemberData(nameof(CreateAuthorCommandValidatorTests.InvalidCommands),
            MemberType = typeof(CreateAuthorCommandValidatorTests))]
        public async Task Send_WhenValidationFails_DoesNotExecuteDomainServiceOrRepository(CreateAuthorCommand command,
            string property)
        {
            //Arrange
            var authors = Substitute.For<IAuthorRepository>();
            var service = Substitute.For<IAuthorDomainService>();
            using var provider = CreateProvider(authors, service);
            using var scope = provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            //Acct
            Func<Task> action = () => mediator.Send(command);

            //Assert
            var error = await action.Should().ThrowExactlyAsync<InvalidCommandException>();
            error.Which.Errors.Should().Contain(failure => failure.PropertyName == property);
            authors.ReceivedCalls().Should().BeEmpty();
            service.ReceivedCalls().Should().BeEmpty();
        }

        private static ServiceProvider CreateProvider(IAuthorRepository authors, IAuthorDomainService service)
        {
            var services = new ServiceCollection();
            services.AddSingleton(authors);
            services.AddSingleton(service);
            services.AddSingleton<ILoggerFactory>(NullLoggerFactory.Instance);
            ApplicationBootstrapper.Init(services);
            return services.BuildServiceProvider();
        }
    }
}