using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shop.Infrastructure.Persistent.Ef.Migrations
{
    /// <inheritdoc />
    public partial class CompleteDomainRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Never guess historical identities or delete incompatible rows while adding relationships.
            migrationBuilder.Sql(@"
IF EXISTS (
    SELECT 1 FROM [order].[OrderItems] i
    LEFT JOIN [catalog].[Books] b ON b.[Id] = i.[Book_BookId]
    LEFT JOIN [catalog].[BookEditions] e ON e.[Id] = i.[Book_BookEditionId]
    LEFT JOIN [seller].[Sellers] s ON s.[Id] = i.[Book_SellerId]
    WHERE b.[Id] IS NULL OR e.[Id] IS NULL OR s.[Id] IS NULL)
    THROW 51001, 'Historical order references are invalid. Review docs/DATABASE.md and repair an approved data copy before applying CompleteDomainRelationships.', 1;
IF EXISTS (
    SELECT 1 FROM [order].[OrderShipments] sh
    LEFT JOIN [seller].[Sellers] s ON s.[Id] = sh.[SellerId]
    WHERE s.[Id] IS NULL)
    THROW 51002, 'Shipment seller references are invalid. Review docs/DATABASE.md before applying CompleteDomainRelationships.', 1;
");
            migrationBuilder.DropForeignKey(
                name: "FK_Cities_States_StateId",
                schema: "address",
                table: "Cities");

            migrationBuilder.DropForeignKey(
                name: "FK_Comments_Books_BookId",
                schema: "comment",
                table: "Comments");

            migrationBuilder.DropForeignKey(
                name: "FK_Comments_Users_UserId",
                schema: "comment",
                table: "Comments");

            migrationBuilder.CreateIndex(
                name: "IX_OrderShipments_SellerId",
                schema: "order",
                table: "OrderShipments",
                column: "SellerId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_Book_BookEditionId",
                schema: "order",
                table: "OrderItems",
                column: "Book_BookEditionId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_Book_BookId",
                schema: "order",
                table: "OrderItems",
                column: "Book_BookId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_Book_SellerId",
                schema: "order",
                table: "OrderItems",
                column: "Book_SellerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cities_States_StateId",
                schema: "address",
                table: "Cities",
                column: "StateId",
                principalSchema: "address",
                principalTable: "States",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Books_BookId",
                schema: "comment",
                table: "Comments",
                column: "BookId",
                principalSchema: "catalog",
                principalTable: "Books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Users_UserId",
                schema: "comment",
                table: "Comments",
                column: "UserId",
                principalSchema: "user",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_BookEditions_Book_BookEditionId",
                schema: "order",
                table: "OrderItems",
                column: "Book_BookEditionId",
                principalSchema: "catalog",
                principalTable: "BookEditions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_Books_Book_BookId",
                schema: "order",
                table: "OrderItems",
                column: "Book_BookId",
                principalSchema: "catalog",
                principalTable: "Books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_Sellers_Book_SellerId",
                schema: "order",
                table: "OrderItems",
                column: "Book_SellerId",
                principalSchema: "seller",
                principalTable: "Sellers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderShipments_Sellers_SellerId",
                schema: "order",
                table: "OrderShipments",
                column: "SellerId",
                principalSchema: "seller",
                principalTable: "Sellers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cities_States_StateId",
                schema: "address",
                table: "Cities");

            migrationBuilder.DropForeignKey(
                name: "FK_Comments_Books_BookId",
                schema: "comment",
                table: "Comments");

            migrationBuilder.DropForeignKey(
                name: "FK_Comments_Users_UserId",
                schema: "comment",
                table: "Comments");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_BookEditions_Book_BookEditionId",
                schema: "order",
                table: "OrderItems");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_Books_Book_BookId",
                schema: "order",
                table: "OrderItems");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_Sellers_Book_SellerId",
                schema: "order",
                table: "OrderItems");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderShipments_Sellers_SellerId",
                schema: "order",
                table: "OrderShipments");

            migrationBuilder.DropIndex(
                name: "IX_OrderShipments_SellerId",
                schema: "order",
                table: "OrderShipments");

            migrationBuilder.DropIndex(
                name: "IX_OrderItems_Book_BookEditionId",
                schema: "order",
                table: "OrderItems");

            migrationBuilder.DropIndex(
                name: "IX_OrderItems_Book_BookId",
                schema: "order",
                table: "OrderItems");

            migrationBuilder.DropIndex(
                name: "IX_OrderItems_Book_SellerId",
                schema: "order",
                table: "OrderItems");

            migrationBuilder.AddForeignKey(
                name: "FK_Cities_States_StateId",
                schema: "address",
                table: "Cities",
                column: "StateId",
                principalSchema: "address",
                principalTable: "States",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Books_BookId",
                schema: "comment",
                table: "Comments",
                column: "BookId",
                principalSchema: "catalog",
                principalTable: "Books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Users_UserId",
                schema: "comment",
                table: "Comments",
                column: "UserId",
                principalSchema: "user",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
