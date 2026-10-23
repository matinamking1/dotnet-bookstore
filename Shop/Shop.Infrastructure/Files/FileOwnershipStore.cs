using Common.Application.Files;
using Microsoft.EntityFrameworkCore;
using Shop.Infrastructure.Persistent.Ef;
namespace Shop.Infrastructure.Files
{
    internal sealed class FileOwnershipStore : IFileOwnershipStore
    {
        private readonly ShopContext _context;
        private readonly TimeProvider _time;
        public FileOwnershipStore(ShopContext context, TimeProvider time) { _context = context; _time = time; }
        public async Task RecordAsync(long userId, string area, string fileName, CancellationToken cancellationToken)
        {
            _context.Set<OwnedUpload>().Add(new OwnedUpload
            {
                UserId = userId,
                Area = area,
                FileName = fileName,
                CreatedAt = _time.GetUtcNow().UtcDateTime
            });
            await _context.SaveChangesAsync(cancellationToken);
        }
        public Task<bool> IsOwnedAsync(long userId, string area, string fileName, CancellationToken cancellationToken) =>
            _context.Set<OwnedUpload>().AnyAsync(x => x.UserId == userId && x.Area == area && x.FileName == fileName, cancellationToken);
    }
}
