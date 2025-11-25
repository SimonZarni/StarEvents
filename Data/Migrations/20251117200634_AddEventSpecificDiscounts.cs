using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StarEvents.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddEventSpecificDiscounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EventId",
                table: "DiscountCodes",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DiscountCodes_EventId",
                table: "DiscountCodes",
                column: "EventId");

            migrationBuilder.AddForeignKey(
                name: "FK_DiscountCodes_Events_EventId",
                table: "DiscountCodes",
                column: "EventId",
                principalTable: "Events",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DiscountCodes_Events_EventId",
                table: "DiscountCodes");

            migrationBuilder.DropIndex(
                name: "IX_DiscountCodes_EventId",
                table: "DiscountCodes");

            migrationBuilder.DropColumn(
                name: "EventId",
                table: "DiscountCodes");
        }
    }
}
