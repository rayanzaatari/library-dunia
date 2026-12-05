using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibrarySystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRelationsAndStockFk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_StockMovements_BookId",
                table: "StockMovements",
                column: "BookId");

            migrationBuilder.AddForeignKey(
                name: "FK_StockMovements_Books_BookId",
                table: "StockMovements",
                column: "BookId",
                principalTable: "Books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockMovements_Books_BookId",
                table: "StockMovements");

            migrationBuilder.DropIndex(
                name: "IX_StockMovements_BookId",
                table: "StockMovements");
        }
    }
}
