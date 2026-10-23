using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using Common.Application.Security;
using Microsoft.Extensions.DependencyInjection;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Services;
using Shop.Infrastructure.Persistent.Ef;
using Test.Infrastructure.Support;

namespace Test.Infrastructure.Security
{
    public sealed class AccessSessionTests : IClassFixture<SqlTestDatabase>
    {
        [SqlServerFact]
        public async Task UploadedImage_WhenRecorded_IsScopedToItsOwnerAndArea()
        {
            //Arrange
            var (userId, _) = await CreateUser();
            using var scope = _database.CreateScope();
            var files = scope.ServiceProvider.GetRequiredService<Common.Application.Files.IFileOwnershipStore>();
            var name = Guid.NewGuid().ToString("N") + ".jpg";

            //Acct
            await files.RecordAsync(userId, "listing-images", name, default);
            var owned = await files.IsOwnedAsync(userId, "listing-images", name, default);
            var otherUser = await files.IsOwnedAsync(long.MaxValue, "listing-images", name, default);
            var otherArea = await files.IsOwnedAsync(userId, "avatars", name, default);

            //Assert
            Assert.True(owned);
            Assert.False(otherUser);
            Assert.False(otherArea);
        }

        [SqlServerFact]
        public async Task Session_WhenExpired_RejectsTokensAndCleanupDeletesTheFamily()
        {
            //Arrange
            var (userId, email) = await CreateUser();
            var tokens = await Login(email);
            using var scope = _database.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ShopContext>();

            //Acct
            await context.Database.ExecuteSqlInterpolatedAsync($"UPDATE [security].[AccessSessions] SET [AccessExpiresAt]=DATEADD(minute,-1,SYSUTCDATETIME()), [RefreshExpiresAt]=DATEADD(minute,-1,SYSUTCDATETIME()) WHERE [UserId]={userId}");
            var account = await WithService(service => service.AuthenticateAsync(tokens.AccessToken, default));
            var refreshed = await WithService(service => service.RefreshAsync(tokens.RefreshToken, default));
            await scope.ServiceProvider.GetRequiredService<IAccessSessionService>().CleanupAsync(default);
            var count = await context.Database.SqlQuery<int>($"SELECT COUNT(*) AS [Value] FROM [security].[AccessSessions] WHERE [UserId]={userId}").SingleAsync();

            //Assert
            Assert.Null(account);
            Assert.Null(refreshed);
            Assert.Equal(0, count);
        }

        [SqlServerFact]
        public async Task Login_WhenLegacyHashIsValid_UpgradesItAndCreatesAUsableSession()
        {
            //Arrange
            var (userId, email) = await CreateUser();
            using var scope = _database.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ShopContext>();
            var legacy = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(Password)));
            await context.Database.ExecuteSqlInterpolatedAsync($"UPDATE [user].[Users] SET [Password]={legacy} WHERE [Id]={userId}");

            //Acct
            var tokens = await Login(email);
            var stored = await context.Users.Where(user => user.Id == userId).Select(user => user.Password).SingleAsync();
            var account = await WithService(service => service.AuthenticateAsync(tokens.AccessToken, default));

            //Assert
            Assert.StartsWith("PBKDF2-SHA256$", stored);
            Assert.NotNull(account);
            Assert.Equal(userId, account.UserId);
        }

        [SqlServerFact]
        public async Task Session_WhenUserVersionChanges_RejectsAccessAndRefresh()
        {
            //Arrange
            var (userId, email) = await CreateUser();
            var tokens = await Login(email);
            using var scope = _database.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ShopContext>();
            var user = await context.Users.AsTracking().SingleAsync(user => user.Id == userId);

            //Acct
            user.SetRole(new());
            await context.SaveChangesAsync();
            var account = await WithService(service => service.AuthenticateAsync(tokens.AccessToken, default));
            var refreshed = await WithService(service => service.RefreshAsync(tokens.RefreshToken, default));

            //Assert
            Assert.Null(account);
            Assert.Null(refreshed);
        }

        private readonly SqlTestDatabase _database;
        private const string Password = "Correct-password-123";
        public AccessSessionTests(SqlTestDatabase database) => _database = database;

        [SqlServerFact]
        public async Task Login_WhenCredentialsInvalid_RejectsAndValidCredentialsCreateARevocableSession()
        {
            //Arrange
            var (userId, email) = await CreateUser();

            //Acct
            var missing = await WithService(service => service.LoginAsync("missing@example.test", Password, default));
            var wrong = await WithService(service => service.LoginAsync(email, "incorrect", default));
            var tokens = await Login(email);
            var account = await WithService(service => service.AuthenticateAsync(tokens.AccessToken, default));

            //Assert
            Assert.Null(missing);
            Assert.Null(wrong);
            Assert.NotNull(account);
            Assert.Equal(userId, account.UserId);
            Assert.Equal(900, tokens.ExpiresIn);
            Assert.Equal("Bearer", tokens.TokenType);
            Assert.Equal(3, tokens.AccessToken.Split('.').Length);
            Assert.Equal(97, tokens.RefreshToken.Length);
            Assert.DoesNotContain(tokens.AccessToken, tokens.ToString());
        }

        [SqlServerFact]
        public async Task Refresh_WhenReused_RevokesTheWholeTokenFamily()
        {
            //Arrange
            var (_, email) = await CreateUser();
            var first = await Login(email);

            //Acct
            var next = await WithService(service => service.RefreshAsync(first.RefreshToken, default));

            //Assert
            Assert.NotNull(next);
            Assert.NotEqual(first.AccessToken, next.AccessToken);
            Assert.Null(await WithService(service => service.AuthenticateAsync(first.AccessToken, default)));

            //Acct
            var replay = await WithService(service => service.RefreshAsync(first.RefreshToken, default));

            //Assert
            Assert.Null(replay);
            Assert.Null(await WithService(service => service.AuthenticateAsync(next.AccessToken, default)));
            Assert.Null(await WithService(service => service.RefreshAsync(next.RefreshToken, default)));
        }

        [SqlServerFact]
        public async Task Revoke_WhenCurrentOrAllSelected_InvalidatesOnlyTheIntendedSessions()
        {
            //Arrange
            var (userId, email) = await CreateUser();
            var first = await Login(email);
            var second = await Login(email);
            var account = await WithService(service => service.AuthenticateAsync(first.AccessToken, default));
            Assert.NotNull(account);

            //Acct
            using (var scope = _database.CreateScope())
                await scope.ServiceProvider.GetRequiredService<IAccessSessionService>().RevokeAsync(userId, account.SessionId, default);

            //Assert
            Assert.Null(await WithService(service => service.AuthenticateAsync(first.AccessToken, default)));
            Assert.NotNull(await WithService(service => service.AuthenticateAsync(second.AccessToken, default)));

            //Acct
            using (var scope = _database.CreateScope())
                await scope.ServiceProvider.GetRequiredService<IAccessSessionService>().RevokeAsync(userId, null, default);

            //Assert
            Assert.Null(await WithService(service => service.AuthenticateAsync(second.AccessToken, default)));
        }

        [SqlServerFact]
        public async Task ChangePassword_WhenVerified_RevokesSessionsAndRejectsTheOldPassword()
        {
            //Arrange
            var (userId, email) = await CreateUser();
            var token = await Login(email);

            //Acct
            var wrong = await WithService(service => service.ChangePasswordAsync(userId, "incorrect", "New-password-123", default));
            var changed = await WithService(service => service.ChangePasswordAsync(userId, Password, "New-password-123", default));

            //Assert
            Assert.False(wrong);
            Assert.True(changed);
            Assert.Null(await WithService(service => service.AuthenticateAsync(token.AccessToken, default)));
            Assert.Null(await WithService(service => service.RefreshAsync(token.RefreshToken, default)));
            Assert.Null(await WithService(service => service.LoginAsync(email, Password, default)));
            Assert.NotNull(await WithService(service => service.LoginAsync(email, "New-password-123", default)));
        }

        [SqlServerFact]
        public async Task Refresh_WhenConcurrent_DoesNotLeaveTwoValidSuccessors()
        {
            //Arrange
            var (_, email) = await CreateUser();
            var initial = await Login(email);

            //Acct
            var results = await Task.WhenAll(
                WithService(service => service.RefreshAsync(initial.RefreshToken, default)),
                WithService(service => service.RefreshAsync(initial.RefreshToken, default)));

            //Assert
            Assert.True(results.Count(result => result != null) <= 1);
            foreach (var result in results.OfType<AccessTokens>())
                Assert.Null(await WithService(service => service.AuthenticateAsync(result.AccessToken, default)));
        }

        private async Task<(long Id, string Email)> CreateUser()
        {
            using var scope = _database.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ShopContext>();
            var email = Guid.NewGuid().ToString("N") + "@example.test";
            var hash = scope.ServiceProvider.GetRequiredService<IPasswordHasher>().Hash(Password);
            var user = User.Register(email, hash, scope.ServiceProvider.GetRequiredService<IUserDomainService>());
            context.Add(user);
            await context.SaveChangesAsync();
            return (user.Id, email);
        }
        private async Task<AccessTokens> Login(string email) =>
            await WithService(service => service.LoginAsync(email, Password, default)) ?? throw new InvalidOperationException("Login failed.");
        private async Task<T> WithService<T>(Func<IAccessSessionService, Task<T>> action)
        {
            using var scope = _database.CreateScope();
            return await action(scope.ServiceProvider.GetRequiredService<IAccessSessionService>());
        }
    }
}
