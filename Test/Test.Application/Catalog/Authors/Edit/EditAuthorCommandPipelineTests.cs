using Common.Application;
using Common.Application.Validation;
using Common.Domain.Exceptions;
using FluentAssertions;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Shop.Application;
using Shop.Application.Catalog.Authors.Edit;
using Shop.Domain.Catalog.Authors.Repository;
using Shop.Domain.Catalog.Authors.Services;
using Shop.Domain.Shared.ValueObject;

namespace Test.Application.Catalog.Authors.Edit
{
    public class EditAuthorCommandPipelineTests
    {
        [Theory]
        [MemberData(nameof(EditAuthorCommandValidatorTests.ValidCommands),
            MemberType = typeof(EditAuthorCommandValidatorTests))]
        public async Task Send_WhenCommandPassesValidation_UpdatesAuthorAndSavesOnce(EditAuthorCommand command)
        {
            //Arrange
            var authors = Substitute.For<IAuthorRepository>();
            var service = Substitute.For<IAuthorDomainService>();
            var author = EditAuthorCommandHandlerTests.ExistingAuthor();
            using var source = new CancellationTokenSource();
            authors.GetTracking(42, source.Token).Returns(author);
            using var provider = CreateProvider(authors, service);
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(command, source.Token);

            //Assert
            result.Status.Should().Be(OperationResultStatus.Success);
            author.Name.Should().Be(command.Name.Trim());
            author.Slug.Should().Be(new Slug(command.Slug));
            author.Biography.Should().Be(command.Biography?.Trim());
            author.Version.Should().Be(1);
            await authors.Received(1).GetTracking(42, source.Token);
            await authors.Received(1).Save(source.Token);
            scope.ServiceProvider.GetServices<IValidator<EditAuthorCommand>>()
                .Should().ContainSingle(validator => validator is EditAuthorCommandValidator);
        }

        [Theory]
        [MemberData(nameof(EditAuthorCommandValidatorTests.InvalidCommands),
            MemberType = typeof(EditAuthorCommandValidatorTests))]
        public async Task Send_WhenValidationFails_DoesNotCallDomainServiceOrRepository(EditAuthorCommand command,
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

        [Fact]
        public async Task Send_WhenValidCommandTargetsMissingAuthor_ReturnsNotFoundWithoutSaving()
        {
            //Arrange
            var authors = Substitute.For<IAuthorRepository>();
            var service = Substitute.For<IAuthorDomainService>();
            using var provider = CreateProvider(authors, service);
            using var scope = provider.CreateScope();

            //Acct
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>()
                .Send(new EditAuthorCommand(42, "Updated", "updated", null));

            //Assert
            result.Status.Should().Be(OperationResultStatus.NotFound);
            await authors.Received(1).GetTracking(42, default);
            await authors.DidNotReceiveWithAnyArgs().Save(default);
            service.ReceivedCalls().Should().BeEmpty();
        }

        [Fact]
        public async Task Send_WhenSlugIsTaken_PropagatesDomainErrorAfterValidationWithoutSaving()
        {
            //Arrange
            var authors = Substitute.For<IAuthorRepository>();
            var service = Substitute.For<IAuthorDomainService>();
            var author = EditAuthorCommandHandlerTests.ExistingAuthor();
            authors.GetTracking(42).Returns(author);
            service.SlugIsInUse(Arg.Any<Slug>(), 42).Returns(true);
            using var provider = CreateProvider(authors, service);
            using var scope = provider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            //Acct
            Func<Task> action = () => mediator.Send(new EditAuthorCommand(42, "Updated", "taken", null));

            //Assert
            await action.Should().ThrowExactlyAsync<SlugIsDuplicateDomainException>();
            author.Name.Should().Be("Original");
            author.Slug.Value.Should().Be("original");
            author.Version.Should().Be(0);
            await authors.DidNotReceiveWithAnyArgs().Save(default);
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