using Shop.Infrastructure.Persistence;
using Common.Query;
using Common.Query.Pagination;
using System.Data;
using System.Data.Common;
using Dapper;
using Shop.Infrastructure.Persistent.Dapper;
using Shop.Query.Security;
using Shop.Domain.Customers.Wallets.Enums;

namespace Shop.Query.Customers.Wallets
{
    public sealed record GetWalletQuery(long UserId, int Page = 1, int Take = 20) : IQuery<WalletDto?>;

    public sealed class WalletDto
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public decimal Balance { get; set; }
        public string Currency => "IRR";
        public int TotalCount { get; set; }
        public IReadOnlyList<WalletEntryDto> Entries { get; set; } = Array.Empty<WalletEntryDto>();
    }

    public sealed class WalletEntryDto
    {
        public Guid TransactionId { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; } = string.Empty;
        public WalletType WalletType { get; set; }
        public bool IsFinally { get; set; }
        public DateTime? FinallyDate { get; set; }
        public string? Reference { get; set; }
    }

    public sealed class GetWalletQueryHandler : IQueryHandler<GetWalletQuery, WalletDto?>
    {
        private readonly DapperContext _context;
        private readonly QueryAccess _access;
        public GetWalletQueryHandler(DapperContext context, QueryAccess access) { _context = context; _access = access; }

        public async Task<WalletDto?> Handle(GetWalletQuery request, CancellationToken cancellationToken)
        {
            _access.RequireUser(request.UserId);
            var skip = PageRequest.CalculateOffset(request.Page, request.Take);
            cancellationToken.ThrowIfCancellationRequested();
            await using var connection = (DbConnection)_context.CreateConnection();
            await connection.OpenAsync(cancellationToken);
            // Keep the balance/count and entry page coherent while concurrent wallet commands commit.
            await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            // Two bounded result sets, no owned-graph materialization or row multiplication.
            WalletDto? wallet;
            using (var rows = await connection.QueryMultipleAsync(new CommandDefinition($@"
SELECT w.[Id],w.[UserId],w.[Balance],
       (SELECT COUNT(*) FROM {DatabaseTables.WalletEntries.QualifiedName} e WHERE e.[WalletAccountId]=w.[Id]) AS TotalCount
FROM {DatabaseTables.WalletAccounts.QualifiedName} w WHERE w.[UserId]=@UserId;
SELECT e.[TransactionId],e.[Price],e.[Description],e.[WalletType],e.[IsFinally],e.[FinallyDate],e.[Reference]
FROM {DatabaseTables.WalletEntries.QualifiedName} e JOIN {DatabaseTables.WalletAccounts.QualifiedName} w ON w.[Id]=e.[WalletAccountId]
WHERE w.[UserId]=@UserId ORDER BY e.[TransactionId] OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;",
                new { request.UserId, Skip = skip, request.Take }, transaction: transaction, commandTimeout: 30, cancellationToken: cancellationToken)))
            {
                wallet = await rows.ReadSingleOrDefaultAsync<WalletDto>();
                var entries = (await rows.ReadAsync<WalletEntryDto>()).AsList();
                if (wallet != null) wallet.Entries = entries;
            }
            cancellationToken.ThrowIfCancellationRequested();
            await transaction.CommitAsync(cancellationToken);
            return wallet;
        }
    }
}
