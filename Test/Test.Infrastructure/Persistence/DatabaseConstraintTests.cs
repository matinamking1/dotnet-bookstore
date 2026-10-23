using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Shop.Domain.Customers.Users;
using Shop.Domain.Customers.Users.Services;
using Test.Infrastructure.Support;

namespace Test.Infrastructure.Persistence
{
    public class DatabaseConstraintTests : IClassFixture<SqlTestDatabase>
    {
        private readonly SqlTestDatabase _database;
        public DatabaseConstraintTests(SqlTestDatabase database) => _database = database;

        public static IEnumerable<object[]> ForeignKeys()
        {
            using var context = new Shop.Infrastructure.Persistent.Ef.ShopContext(new DbContextOptionsBuilder<Shop.Infrastructure.Persistent.Ef.ShopContext>()
                .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=ModelOnly;Integrated Security=true").Options);
            foreach (var table in context.Model.GetRelationalModel().Tables)
                foreach (var foreignKey in table.ForeignKeyConstraints)
                    yield return new object[] { table.Schema ?? "dbo", table.Name, foreignKey.Columns.Select(x => x.Name).ToArray(), foreignKey.Name };
        }

        [SqlServerTheory]
        [MemberData(nameof(ForeignKeys))]
        public async Task Every_physical_foreign_key_rejects_an_orphan_row(string schema, string table, string[] columns, string name)
        {
            //Arrange
            await using var session = await _database.OpenSession();
            await FinancialGraph.Create(session, _database);
            if (schema == "security")
            {
                var sessionId = Guid.NewGuid();
                await session.Context.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO [security].[AccessSessions] ([Id],[UserId],[UserVersion],[AccessHash],[RefreshHash],[AccessExpiresAt],[RefreshExpiresAt],[Version]) VALUES ({sessionId},{_database.UserId},0,{new string('A', 64)},{new string('B', 64)},SYSUTCDATETIME(),DATEADD(day,7,SYSUTCDATETIME()),1)");
                await session.Context.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO [security].[UsedRefreshTokens] ([Hash],[SessionId]) VALUES ({new string('C', 64)},{sessionId})");
                await session.Context.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO [security].[OwnedUploads] ([Area],[FileName],[UserId],[CreatedAt]) VALUES ('listing-images','test.jpg',{_database.UserId},SYSUTCDATETIME())");
            }
            var assignments = string.Join(",", columns.Select(column => "[" + column + "]=@missing"));
            // Identifiers come from trusted EF metadata; the attempted key is a SQL parameter.
            await using var command = session.Context.Database.GetDbConnection().CreateCommand();
            command.Transaction = session.Context.Database.CurrentTransaction?.GetDbTransaction();
            command.CommandText = $"UPDATE [{schema}].[{table}] SET {assignments}";
            command.Parameters.Add(new SqlParameter("@missing", table == "UsedRefreshTokens" ? (object)Guid.NewGuid() : long.MaxValue));

            //Acct
            var error = await Assert.ThrowsAsync<SqlException>(() => command.ExecuteNonQueryAsync());

            //Assert
            Assert.Equal(547, error.Number);
            Assert.Contains(name, error.Message);
        }

        [SqlServerTheory]
        [InlineData("UPDATE [catalog].[BookEditions] SET [PageCount]=0", "CK_BookEditions_Numbers")]
        [InlineData("UPDATE [catalog].[BookEditions] SET [EditionNumber]=0", "CK_BookEditions_Numbers")]
        [InlineData("UPDATE [catalog].[BookEditions] SET [PublicationYear]=0", "CK_BookEditions_Numbers")]
        [InlineData("UPDATE [catalog].[BookEditions] SET [PublicationYear]=10000", "CK_BookEditions_Numbers")]
        [InlineData("UPDATE [catalog].[BookEditions] SET [Format]=99", "CK_BookEditions_Format")]
        [InlineData("UPDATE [seller].[Listings] SET [Count]=-1", "CK_Listings_StockPrice")]
        [InlineData("UPDATE [seller].[Listings] SET [Price]=0", "CK_Listings_StockPrice")]
        [InlineData("UPDATE [seller].[Listings] SET [DiscountPercentage]=-1", "CK_Listings_Discount")]
        [InlineData("UPDATE [seller].[Listings] SET [DiscountPercentage]=100", "CK_Listings_Discount")]
        [InlineData("UPDATE [seller].[Listings] SET [Condition]=99", "CK_Listings_Condition")]
        [InlineData("UPDATE [seller].[Listings] SET [ActualImageName]=NULL", "CK_Listings_Condition")]
        [InlineData("UPDATE [seller].[StockReservations] SET [Quantity]=0", "CK_StockReservations_Quantity")]
        [InlineData("UPDATE [user].[WalletAccounts] SET [Balance]=-1", "CK_WalletAccounts_Balance")]
        [InlineData("UPDATE [user].[WalletEntries] SET [Price]=0", "CK_WalletEntries_Amount")]
        [InlineData("UPDATE [order].[OrderItems] SET [Count]=0", "CK_OrderItems_QuantityPrice")]
        [InlineData("UPDATE [order].[OrderItems] SET [Price]=0", "CK_OrderItems_QuantityPrice")]
        public async Task SqlServer_rejects_values_that_violate_business_check_constraints(string sql, string constraint)
        {
            await using var session = await _database.OpenSession();
            await FinancialGraph.Create(session, _database);
            var error = await Assert.ThrowsAsync<SqlException>(() => session.Context.Database.ExecuteSqlRawAsync(sql));
            Assert.Equal(547, error.Number);
            Assert.Contains(constraint, error.Message);
        }

        [SqlServerTheory]
        [InlineData("[catalog].[Books]", "IX_Books_Slug")]
        [InlineData("[category].[Categories]", "IX_Categories_Slug")]
        [InlineData("[catalog].[BookEditions]", "IX_BookEditions_Isbn")]
        [InlineData("[address].[Cities]", "IX_Cities_StateId_Name")]
        [InlineData("[user].[Users]", "IX_Users_Email")]
        [InlineData("[user].[Users]", "IX_Users_PhoneNumber")]
        [InlineData("[user].[WalletAccounts]", "IX_WalletAccounts_UserId")]
        [InlineData("[user].[WalletEntries]", "IX_WalletEntries_Reference")]
        [InlineData("[user].[Wishlists]", "IX_Wishlists_UserId")]
        [InlineData("[user].[WishlistItems]", "IX_WishlistItems_WishlistId_BookId_BookEditionId")]
        [InlineData("[role].[Roles]", "IX_Roles_Title")]
        [InlineData("[seller].[Sellers]", "IX_Sellers_NationalCode")]
        [InlineData("[seller].[Sellers]", "IX_Sellers_UserId")]
        [InlineData("[order].[Orders]", "IX_Orders_UserId")]
        [InlineData("[order].[Orders]", "IX_Orders_PaymentReference")]
        [InlineData("[order].[OrderItems]", "IX_OrderItems_OrderId_ListingId")]
        [InlineData("[order].[OrderShipments]", "IX_OrderShipments_OrderId_SellerId")]
        [InlineData("[user].[UserRoles]", "IX_UserRoles_UserId_RoleId")]
        [InlineData("[catalog].[BookImages]", "IX_BookImages_BookId_Sequence")]
        [InlineData("[catalog].[BookSpecifications]", "IX_BookSpecifications_BookId_Key")]
        [InlineData("[catalog].[BookAuthors]", "PK_BookAuthors")]
        public async Task Unique_keys_reject_duplicates_even_when_application_checks_are_bypassed(string table, string index)
        {
            await using var session = await _database.OpenSession();
            await FinancialGraph.Create(session, _database);
            var overrides = new Dictionary<string, string>();
            var filter = "1=1";
            if (table == "[user].[WalletEntries]") overrides["TransactionId"] = "NEWID()";
            if (index == "IX_Users_Email") overrides["PhoneNumber"] = "NULL";
            if (index == "IX_Users_PhoneNumber") overrides["Email"] = "N'unique-phone@example.com'";
            if (index == "IX_Sellers_UserId") overrides["NationalCode"] = "'9876543210'";
            if (index == "IX_Sellers_NationalCode")
            {
                var user = User.Register("other-seller@example.com", "test-hash", session.Get<IUserDomainService>());
                session.Context.Add(user); await session.Context.SaveChangesAsync();
                overrides["UserId"] = user.Id.ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
            if (index == "IX_Orders_UserId") filter = "[Status]=0";
            if (index == "IX_Orders_PaymentReference") filter = "[PaymentReference] IS NOT NULL";
            var sql = await CloneStatement(session, table, overrides, filter);
            var error = await Assert.ThrowsAsync<SqlException>(() => session.Context.Database.ExecuteSqlRawAsync(sql));
            Assert.Contains(error.Number, new[] { 2601, 2627 });
            Assert.Contains(index, error.Message);
        }

        [SqlServerFact]
        public async Task Filtered_indexes_allow_multiple_missing_isbns_phones_and_payment_references()
        {
            await using var session = await _database.OpenSession();
            var editionClone = await CloneStatement(session, "[catalog].[BookEditions]", new() { ["Isbn"] = "NULL" });
            Assert.Equal(1, await session.Context.Database.ExecuteSqlRawAsync(editionClone));
            Assert.Equal(1, await session.Context.Database.ExecuteSqlRawAsync(editionClone));
            var usersClone = await CloneStatement(session, "[user].[Users]", new() { ["Email"] = "CONVERT(nvarchar(36),NEWID())+'@example.com'", ["PhoneNumber"] = "NULL" });
            Assert.Equal(1, await session.Context.Database.ExecuteSqlRawAsync(usersClone));
            Assert.Equal(1, await session.Context.Database.ExecuteSqlRawAsync(usersClone));
            await FinancialGraph.Create(session, _database);
            var orderClone = await CloneStatement(session, "[order].[Orders]", new() { ["PaymentReference"] = "NULL" }, "[Status]<>0");
            Assert.Equal(1, await session.Context.Database.ExecuteSqlRawAsync(orderClone));
            Assert.Equal(1, await session.Context.Database.ExecuteSqlRawAsync(orderClone));
        }

        [SqlServerTheory]
        [InlineData("UPDATE [seller].[Listings] SET [SellerId]=9223372036854775807")]
        [InlineData("UPDATE [seller].[Listings] SET [BookEditionId]=9223372036854775807")]
        [InlineData("UPDATE [catalog].[BookEditions] SET [BookId]=9223372036854775807")]
        [InlineData("UPDATE [order].[Orders] SET [UserId]=9223372036854775807 WHERE [Status]=0")]
        [InlineData("UPDATE [user].[Addresses] SET [CityId]=9223372036854775807")]
        [InlineData("DELETE FROM [catalog].[Books]")]
        [InlineData("DELETE FROM [catalog].[BookEditions]")]
        [InlineData("DELETE FROM [seller].[Sellers]")]
        [InlineData("DELETE FROM [user].[Users]")]
        [InlineData("DELETE FROM [category].[Categories]")]
        public async Task Foreign_keys_and_restricted_deletes_preserve_referenced_history(string sql)
        {
            await using var session = await _database.OpenSession();
            await FinancialGraph.Create(session, _database);
            var error = await Assert.ThrowsAsync<SqlException>(() => session.Context.Database.ExecuteSqlRawAsync(sql));
            Assert.Equal(547, error.Number);
            Assert.Equal(1, await session.Context.Books.CountAsync());
            Assert.Equal(1, await session.Context.Sellers.CountAsync());
        }

        [SqlServerTheory]
        [InlineData("UPDATE [catalog].[Books] SET [Title]=NULL", 515)]
        [InlineData("UPDATE [catalog].[Books] SET [Title]=REPLICATE(N'x',201)", 2628)]
        [InlineData("UPDATE [seller].[Listings] SET [Price]=10000000000000000", 8115)]
        public async Task Required_length_and_precision_limits_are_enforced_by_sql(string sql, int errorNumber)
        {
            await using var session = await _database.OpenSession();
            var error = await Assert.ThrowsAsync<SqlException>(() => session.Context.Database.ExecuteSqlRawAsync(sql));
            // Older SQL Server configurations use 8152 rather than verbose truncation error 2628.
            if (errorNumber == 2628) Assert.Contains(error.Number, new[] { 2628, 8152 });
            else Assert.Equal(errorNumber, error.Number);
        }

        private static async Task<string> CloneStatement(SqlTestSession session, string table,
            Dictionary<string, string> overrides, string filter = "1=1")
        {
            // Table/filter/expressions are fixed test data, never request input. Identity columns are regenerated.
            var columns = await session.Context.Database.SqlQuery<string>($"SELECT [name] AS [Value] FROM sys.columns WHERE object_id=OBJECT_ID({table}) AND is_identity=0 AND is_computed=0 ORDER BY column_id").ToListAsync();
            Assert.NotEmpty(columns);
            var names = string.Join(",", columns.Select(column => "[" + column + "]"));
            var values = string.Join(",", columns.Select(column => overrides.GetValueOrDefault(column, "[" + column + "]")));
            return $"INSERT INTO {table} ({names}) SELECT TOP(1) {values} FROM {table} WHERE {filter}";
        }
    }
}
