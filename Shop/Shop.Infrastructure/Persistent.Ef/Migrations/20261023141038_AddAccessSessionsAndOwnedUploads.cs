using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shop.Infrastructure.Persistent.Ef.Migrations
{
    /// <inheritdoc />
    public partial class AddAccessSessionsAndOwnedUploads : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "security");

            migrationBuilder.CreateTable(
                name: "AccessSessions",
                schema: "security",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    UserVersion = table.Column<long>(type: "bigint", nullable: false),
                    AccessHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    RefreshHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    AccessExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RefreshExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RevokedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Version = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccessSessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccessSessions_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "user",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OwnedUploads",
                schema: "security",
                columns: table => new
                {
                    FileName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Area = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OwnedUploads", x => new { x.Area, x.FileName });
                    table.ForeignKey(
                        name: "FK_OwnedUploads_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "user",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UsedRefreshTokens",
                schema: "security",
                columns: table => new
                {
                    Hash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsedRefreshTokens", x => x.Hash);
                    table.ForeignKey(
                        name: "FK_UsedRefreshTokens_AccessSessions_SessionId",
                        column: x => x.SessionId,
                        principalSchema: "security",
                        principalTable: "AccessSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AccessSessions_AccessHash",
                schema: "security",
                table: "AccessSessions",
                column: "AccessHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AccessSessions_RefreshExpiresAt",
                schema: "security",
                table: "AccessSessions",
                column: "RefreshExpiresAt");

            migrationBuilder.CreateIndex(
                name: "IX_AccessSessions_UserId",
                schema: "security",
                table: "AccessSessions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_OwnedUploads_UserId",
                schema: "security",
                table: "OwnedUploads",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UsedRefreshTokens_SessionId",
                schema: "security",
                table: "UsedRefreshTokens",
                column: "SessionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OwnedUploads",
                schema: "security");

            migrationBuilder.DropTable(
                name: "UsedRefreshTokens",
                schema: "security");

            migrationBuilder.DropTable(
                name: "AccessSessions",
                schema: "security");
        }
    }
}
