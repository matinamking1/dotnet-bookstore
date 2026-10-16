using Common.Application;
using Common.Application.Validation;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shop.Application;
using Shop.Application.Customers.Users.Register;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Repository;
using Shop.Domain.Customers.Users.Services;

namespace Test.Application.Common
{
    public class ValidationPipelineTests
    {
        private sealed record Input(string Value) : IRequest<int>;

        [Fact]
        public async Task Async_rules_run_and_return_structured_errors_without_calling_handler()
        {
            var validator = new InlineValidator<Input>();
            validator.RuleFor(x => x.Value).MustAsync((value, token) => Task.FromResult(value == "valid"))
                .WithErrorCode("InvalidValue");
            var behavior = new CommandValidationBehavior<Input, int>(new[] { validator });
            var called = false;
            var error = await Assert.ThrowsAsync<InvalidCommandException>(() => behavior.Handle(new Input("invalid"),
                _ => { called = true; return Task.FromResult(1); }, CancellationToken.None));
            Assert.False(called);
            Assert.Equal("Value", Assert.Single(error.Errors).PropertyName);
            Assert.Equal("InvalidValue", error.Errors[0].ErrorCode);
        }

        [Fact]
        public async Task Validators_run_sequentially_and_pass_the_same_cancellation_token()
        {
            using var source = new CancellationTokenSource();
            var calls = new List<int>();
            var first = new InlineValidator<Input>();
            var second = new InlineValidator<Input>();
            first.RuleFor(x => x.Value).MustAsync(async (_, token) =>
            {
                Assert.Equal(source.Token, token);
                await Task.Yield(); calls.Add(1); return true;
            });
            second.RuleFor(x => x.Value).MustAsync((_, token) =>
            {
                Assert.Equal(new[] { 1 }, calls); calls.Add(2); return Task.FromResult(true);
            });
            var behavior = new CommandValidationBehavior<Input, int>(new IValidator<Input>[] { first, second });
            var result = await behavior.Handle(new Input("valid"), token =>
            {
                Assert.Equal(source.Token, token); return Task.FromResult(7);
            }, source.Token);
            Assert.Equal(7, result);
            Assert.Equal(new[] { 1, 2 }, calls);
        }

        [Fact]
        public async Task Cancellation_prevents_validation_and_handler_execution()
        {
            using var source = new CancellationTokenSource(); source.Cancel();
            var behavior = new CommandValidationBehavior<Input, int>(Array.Empty<IValidator<Input>>());
            var called = false;
            await Assert.ThrowsAsync<OperationCanceledException>(() => behavior.Handle(new Input("valid"),
                _ => { called = true; return Task.FromResult(1); }, source.Token));
            Assert.False(called);
        }

        [Fact]
        public async Task MediatR_registration_validates_input_before_repository_writes()
        {
            var services = new ServiceCollection();
            services.AddSingleton<Microsoft.Extensions.Logging.ILoggerFactory>(Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);
            var users = Substitute.For<IUserRepository>();
            services.AddSingleton(users);
            services.AddSingleton(Substitute.For<global::Common.Application.Security.IPasswordHasher>());
            services.AddSingleton(Substitute.For<IUserDomainService>());
            ApplicationBootstrapper.Init(services);
            ApplicationBootstrapper.Init(services);
            Assert.Single(services, x => x.ServiceType == typeof(IPipelineBehavior<,>));
            using var provider = services.BuildServiceProvider();
            await Assert.ThrowsAsync<InvalidCommandException>(() => provider.GetRequiredService<IMediator>()
                .Send(new RegisterUserCommand("invalid-email", "short")));
            users.DidNotReceive().Add(Arg.Any<User>());
            await users.DidNotReceive().Save();
        }
    }
}
