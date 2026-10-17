using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shop.Infrastructure.Persistent.Ef.Migrations
{
    /// <inheritdoc />
    public partial class IntroduceAuthorAggregate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM [catalog].[BookAuthors])
    THROW 51003, 'Legacy author names require an explicit identity mapping before IntroduceAuthorAggregate. No rows were changed.', 1;");
            migrationBuilder.DropPrimaryKey(
                name: "PK_BookAuthors",
                schema: "catalog",
                table: "BookAuthors");

            migrationBuilder.DropColumn(
                name: "Name",
                schema: "catalog",
                table: "BookAuthors");

            migrationBuilder.AddColumn<long>(
                name: "AuthorId",
                schema: "catalog",
                table: "BookAuthors",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddPrimaryKey(
                name: "PK_BookAuthors",
                schema: "catalog",
                table: "BookAuthors",
                columns: new[] { "BookId", "AuthorId" });

            migrationBuilder.CreateTable(
                name: "Authors",
                schema: "catalog",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Biography = table.Column<string>(type: "nvarchar(max)", maxLength: 20000, nullable: true),
                    Version = table.Column<long>(type: "bigint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Authors", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BookAuthors_AuthorId",
                schema: "catalog",
                table: "BookAuthors",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_Authors_Slug",
                schema: "catalog",
                table: "Authors",
                column: "Slug",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_BookAuthors_Authors_AuthorId",
                schema: "catalog",
                table: "BookAuthors",
                column: "AuthorId",
                principalSchema: "catalog",
                principalTable: "Authors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM [catalog].[Authors])
    THROW 51004, 'Author profiles must be exported and an approved rollback mapping supplied before reverting IntroduceAuthorAggregate.', 1;");
            migrationBuilder.DropForeignKey(
                name: "FK_BookAuthors_Authors_AuthorId",
                schema: "catalog",
                table: "BookAuthors");

            migrationBuilder.DropTable(
                name: "Authors",
                schema: "catalog");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BookAuthors",
                schema: "catalog",
                table: "BookAuthors");

            migrationBuilder.DropIndex(
                name: "IX_BookAuthors_AuthorId",
                schema: "catalog",
                table: "BookAuthors");

            migrationBuilder.DropColumn(
                name: "AuthorId",
                schema: "catalog",
                table: "BookAuthors");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                schema: "catalog",
                table: "BookAuthors",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BookAuthors",
                schema: "catalog",
                table: "BookAuthors",
                columns: new[] { "BookId", "Name" });
        }
    }
}
