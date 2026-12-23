using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StockFlow.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class FixStockMovementRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockMovements_Products_ProductId1",
                table: "StockMovements");

            migrationBuilder.DropIndex(
                name: "IX_StockMovements_ProductId1",
                table: "StockMovements");

            migrationBuilder.DropColumn(
                name: "ProductId1",
                table: "StockMovements");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProductId1",
                table: "StockMovements",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockMovements_ProductId1",
                table: "StockMovements",
                column: "ProductId1");

            migrationBuilder.AddForeignKey(
                name: "FK_StockMovements_Products_ProductId1",
                table: "StockMovements",
                column: "ProductId1",
                principalTable: "Products",
                principalColumn: "Id");
        }
    }
}
