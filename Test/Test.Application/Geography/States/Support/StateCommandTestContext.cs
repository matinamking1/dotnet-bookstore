using Common.Domain;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Shop.Application;
using Shop.Application.Geography.States.Create;
using Shop.Application.Geography.States.Edit;
using Shop.Domain.Geography.States;
using Shop.Domain.Geography.States.Repository;

namespace Test.Application.Geography.States.Support
{
    internal sealed class StateCommandTestContext
    {
        public IStateRepository States { get; } = Substitute.For<IStateRepository>();
        public CreateStateCommandHandler CreateHandler() => new(States);
        public EditStateCommandHandler EditHandler() => new(States);

        public State ExistingState(long id = 42)
        {
            var state = new State("Original");
            var identity = typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))
                           ?? throw new InvalidOperationException("Identity is missing.");
            identity.SetValue(state, id);
            States.GetTracking(id, Arg.Any<CancellationToken>()).Returns(state);
            return state;
        }

        public ServiceProvider Provider()
        {
            var services = new ServiceCollection();
            services.AddSingleton(States);
            services.AddSingleton<ILoggerFactory>(NullLoggerFactory.Instance);
            ApplicationBootstrapper.Init(services);
            return services.BuildServiceProvider();
        }
    }
}