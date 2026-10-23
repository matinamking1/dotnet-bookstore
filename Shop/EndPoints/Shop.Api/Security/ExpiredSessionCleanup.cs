using Common.Application.Security;
namespace Shop.Api.Security
{
    public sealed class ExpiredSessionCleanup : BackgroundService
    {
        private readonly IServiceScopeFactory _scopes;
        private readonly ILogger<ExpiredSessionCleanup> _logger;
        public ExpiredSessionCleanup(IServiceScopeFactory scopes, ILogger<ExpiredSessionCleanup> logger)
        {
            _scopes = scopes;
            _logger = logger;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromHours(1));
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                try
                {
                    using var scope = _scopes.CreateScope();
                    await scope.ServiceProvider.GetRequiredService<IAccessSessionService>().CleanupAsync(stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { return; }
                catch (Exception error) { _logger.LogError(error, "Expired session cleanup failed."); }
            }
        }
    }
}
