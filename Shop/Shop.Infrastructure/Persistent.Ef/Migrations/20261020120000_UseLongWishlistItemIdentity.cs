using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shop.Infrastructure.Persistent.Ef.Migrations
{
    public partial class UseLongWishlistItemIdentity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Never silently discard the identifiers of persisted wishlists.
            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM [user].[WishlistItems])
    THROW 51005, 'WishlistItems requires an explicit Guid-to-long identity mapping before UseLongWishlistItemIdentity. No rows were changed.', 1;");
            migrationBuilder.DropPrimaryKey(name: "PK_WishlistItems", schema: "user", table: "WishlistItems");
            migrationBuilder.DropColumn(name: "Id", schema: "user", table: "WishlistItems");
            migrationBuilder.AddColumn<long>(name: "Id", schema: "user", table: "WishlistItems",
                type: "bigint", nullable: false).Annotation("SqlServer:Identity", "1, 1");
            migrationBuilder.AddColumn<DateTime>(name: "CreatedAt", schema: "user", table: "WishlistItems",
                type: "datetime2", nullable: false, defaultValue: DateTime.UnixEpoch);
            migrationBuilder.AddPrimaryKey(name: "PK_WishlistItems", schema: "user", table: "WishlistItems", column: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM [user].[WishlistItems])
    THROW 51006, 'WishlistItems requires an explicit long-to-Guid identity mapping before reverting UseLongWishlistItemIdentity. No rows were changed.', 1;");
            migrationBuilder.DropPrimaryKey(name: "PK_WishlistItems", schema: "user", table: "WishlistItems");
            migrationBuilder.DropColumn(name: "Id", schema: "user", table: "WishlistItems");
            migrationBuilder.DropColumn(name: "CreatedAt", schema: "user", table: "WishlistItems");
            migrationBuilder.AddColumn<Guid>(name: "Id", schema: "user", table: "WishlistItems",
                type: "uniqueidentifier", nullable: false, defaultValue: Guid.Empty);
            migrationBuilder.AddPrimaryKey(name: "PK_WishlistItems", schema: "user", table: "WishlistItems", column: "Id");
        }
    }
}
