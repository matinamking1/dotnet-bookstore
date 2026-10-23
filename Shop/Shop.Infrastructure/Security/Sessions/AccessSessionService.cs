using System.Security.Cryptography;
using System.Text;
using Common.Application.Security;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;

namespace Shop.Infrastructure.Security.Sessions
{
    internal sealed class AccessSessionService : IAccessSessionService
    {
        private static readonly string DummyHash = new Pbkdf2PasswordHasher().Hash(Convert.ToHexString(RandomNumberGenerator.GetBytes(32)));
        private readonly ShopContext _context;
        private readonly IPasswordHasher _hasher;
        private readonly TimeProvider _time;
        private readonly IAccessTokenService _tokens;

        public AccessSessionService(ShopContext context, IPasswordHasher hasher, TimeProvider time, IAccessTokenService tokens)
        {
            _context = context;
            _hasher = hasher;
            _time = time;
            _tokens = tokens;
        }

        public async Task<AccessTokens?> LoginAsync(string email, string password, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(email) || email.Length > 256 || string.IsNullOrEmpty(password) || password.Length > 128)
                return null;
            var normalized = email.Trim().ToLowerInvariant();
            var user = await _context.Users.Where(x => x.Email == normalized)
                .Select(x => new { x.Id, x.Password, x.Version }).SingleOrDefaultAsync(cancellationToken);
            if (user != null && !user.Password.StartsWith("PBKDF2-SHA256$", StringComparison.Ordinal))
                _hasher.Verify(DummyHash, password);
            var matches = _hasher.Verify(user?.Password ?? DummyHash, password);
            cancellationToken.ThrowIfCancellationRequested();
            if (!matches || user == null) return null;
            var version = user.Version;
            if (!user.Password.StartsWith("PBKDF2-SHA256$", StringComparison.Ordinal))
            {
                var tracked = await _context.Users.AsTracking().SingleAsync(x => x.Id == user.Id, cancellationToken);
                if (tracked.Version != version || tracked.Password != user.Password) return null;
                tracked.ChangePasswordHash(_hasher.Hash(password));
                try { await _context.SaveChangesAsync(cancellationToken); }
                catch (DbUpdateConcurrencyException) { return null; }
                version = tracked.Version;
            }
            var session = new AccessSession
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                UserVersion = version,
                RefreshExpiresAt = _time.GetUtcNow().UtcDateTime.AddDays(7)
            };
            var tokens = Rotate(session);
            _context.Set<AccessSession>().Add(session);
            await _context.SaveChangesAsync(cancellationToken);
            return tokens;
        }

        public async Task<AccessTokens?> RefreshAsync(string refreshToken, CancellationToken cancellationToken)
        {
            if (refreshToken == null || refreshToken.Length != 97 || refreshToken[32] != '.' ||
                !Guid.TryParseExact(refreshToken[..32], "N", out var id)) return null;
            var now = _time.GetUtcNow().UtcDateTime;
            var session = await _context.Set<AccessSession>().AsTracking().SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
            if (session == null || session.RevokedAt != null || session.RefreshExpiresAt <= now) return null;
            var hash = Hash(refreshToken);
            if (!FixedEquals(hash, session.RefreshHash))
            {
                if (await _context.Set<UsedRefreshToken>().AnyAsync(x => x.Hash == hash && x.SessionId == id, cancellationToken))
                    await RevokeAsync(session.UserId, id, cancellationToken);
                return null;
            }
            if (!await _context.Users.AnyAsync(x => x.Id == session.UserId && x.Version == session.UserVersion, cancellationToken))
            {
                await RevokeAsync(session.UserId, id, cancellationToken);
                return null;
            }
            _context.Set<UsedRefreshToken>().Add(new UsedRefreshToken { Hash = hash, SessionId = id });
            var tokens = Rotate(session);
            try { await _context.SaveChangesAsync(cancellationToken); }
            catch (DbUpdateException)
            {
                // A concurrent refresh is a replay: invalidate the family, never issue two successors.
                await RevokeAsync(session.UserId, id, cancellationToken);
                return null;
            }
            return tokens;
        }

        public async Task<AuthenticatedAccount?> AuthenticateAsync(string accessToken, CancellationToken cancellationToken)
        {
            var identity = await _tokens.ValidateAsync(accessToken, cancellationToken);
            if (identity == null) return null;
            var hash = Hash(accessToken);
            var now = _time.GetUtcNow().UtcDateTime;
            var session = await _context.Set<AccessSession>().Where(x => x.Id == identity.SessionId && x.UserId == identity.UserId && x.AccessHash == hash &&
                    x.RevokedAt == null && x.AccessExpiresAt > now && x.RefreshExpiresAt > now)
                .Select(x => new { x.Id, x.UserId, x.UserVersion }).SingleOrDefaultAsync(cancellationToken);
            if (session == null) return null;
            var user = await _context.Users.Where(x => x.Id == session.UserId && x.Version == session.UserVersion)
                .Select(x => new { x.Id, Roles = x.Roles.Select(r => r.RoleId).ToList() }).SingleOrDefaultAsync(cancellationToken);
            if (user == null) return null;
            var permissions = await _context.Roles.Where(x => user.Roles.Contains(x.Id))
                .SelectMany(x => x.RolePermissions.Select(p => (int)p.Permission)).Distinct().ToListAsync(cancellationToken);
            var seller = await _context.Sellers.Where(x => x.UserId == user.Id).Select(x => (long?)x.Id)
                .SingleOrDefaultAsync(cancellationToken);
            return new AuthenticatedAccount(user.Id, seller, session.Id, permissions);
        }

        public async Task<bool> ChangePasswordAsync(long userId, string currentPassword, string newPassword,
            CancellationToken cancellationToken)
        {
            if (newPassword == null || newPassword.Length < 12 || newPassword.Length > 30 ||
                currentPassword == null || currentPassword.Length > 128) return false;
            var user = await _context.Users.AsTracking().SingleOrDefaultAsync(x => x.Id == userId, cancellationToken);
            if (user == null || !_hasher.Verify(user.Password, currentPassword)) return false;
            cancellationToken.ThrowIfCancellationRequested();
            user.ChangePasswordHash(_hasher.Hash(newPassword));
            await _context.SaveChangesAsync(cancellationToken);
            await RevokeAsync(userId, null, cancellationToken);
            return true;
        }

        public Task CleanupAsync(CancellationToken cancellationToken)
        {
            var now = _time.GetUtcNow().UtcDateTime;
            return _context.Set<AccessSession>().Where(x => x.RefreshExpiresAt <= now)
                .ExecuteDeleteAsync(cancellationToken);
        }

        public async Task RevokeAsync(long userId, Guid? sessionId, CancellationToken cancellationToken)
        {
            var now = _time.GetUtcNow().UtcDateTime;
            await _context.Set<AccessSession>().Where(x => x.UserId == userId && (!sessionId.HasValue || x.Id == sessionId))
                .ExecuteUpdateAsync(set => set.SetProperty(x => x.RevokedAt, now).SetProperty(x => x.Version, x => x.Version + 1), cancellationToken);
        }

        private AccessTokens Rotate(AccessSession session)
        {
            session.AccessExpiresAt = _time.GetUtcNow().UtcDateTime.AddMinutes(15);
            var access = _tokens.Create(session.UserId, session.Id, session.AccessExpiresAt);
            var refresh = session.Id.ToString("N") + "." + Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
            session.AccessHash = Hash(access);
            session.RefreshHash = Hash(refresh);
            session.Version++;
            return new AccessTokens(access, refresh, 900);
        }

        private static string Hash(string token) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
        private static bool FixedEquals(string left, string right) => CryptographicOperations.FixedTimeEquals(
            Encoding.ASCII.GetBytes(left), Encoding.ASCII.GetBytes(right));
    }
}
