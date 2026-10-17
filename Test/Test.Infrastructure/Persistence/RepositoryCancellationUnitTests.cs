using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Shop.Domain.Geography.States;
using Shop.Infrastructure.Persistent.Ef;
using Shop.Infrastructure.Persistent.Ef.Shared;

namespace Test.Infrastructure.Persistence
{
    public class RepositoryCancellationUnitTests
    {
        private sealed class CancelSaveInterceptor : SaveChangesInterceptor
        {
            public CancellationToken ReceivedToken { get; private set; }

            public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
                DbContextEventData eventData, InterceptionResult<int> result,
                CancellationToken cancellationToken = default)
            {
                ReceivedToken = cancellationToken;
                cancellationToken.ThrowIfCancellationRequested();
                throw new InvalidOperationException("This test must never access a database.");
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Cancelled_add_does_not_stage_entities(bool range)
        {
            await using var context = new ShopContext(new DbContextOptionsBuilder<ShopContext>()
                .UseSqlServer("Server=unused.invalid;Database=Unused;Integrated Security=true").Options);
            var repository = new BaseRepository<State>(context);
            var state = new State("Cancelled");
            using var source = new CancellationTokenSource();
            source.Cancel();

            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => range
                ? repository.AddRange(new[] { state }, source.Token)
                : repository.AddAsync(state, source.Token));

            Assert.Empty(context.ChangeTracker.Entries());
        }

        [Fact]
        public async Task Save_passes_the_original_token_to_EF_and_propagates_cancellation()
        {
            var interceptor = new CancelSaveInterceptor();
            await using var context = new ShopContext(new DbContextOptionsBuilder<ShopContext>()
                .UseSqlServer("Server=unused.invalid;Database=Unused;Integrated Security=true")
                .AddInterceptors(interceptor).Options);
            var repository = new BaseRepository<State>(context);
            using var source = new CancellationTokenSource();
            source.Cancel();

            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => repository.Save(source.Token));

            Assert.Equal(source.Token, interceptor.ReceivedToken);
        }
    }
}
