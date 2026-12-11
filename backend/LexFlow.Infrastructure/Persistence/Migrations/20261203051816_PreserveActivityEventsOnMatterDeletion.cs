using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LexFlow.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PreserveActivityEventsOnMatterDeletion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ActivityEvents_Matters_MatterId",
                table: "ActivityEvents");

            migrationBuilder.AlterColumn<int>(
                name: "MatterId",
                table: "ActivityEvents",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityEvents_Matters_MatterId",
                table: "ActivityEvents",
                column: "MatterId",
                principalTable: "Matters",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ActivityEvents_Matters_MatterId",
                table: "ActivityEvents");

            migrationBuilder.AlterColumn<int>(
                name: "MatterId",
                table: "ActivityEvents",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ActivityEvents_Matters_MatterId",
                table: "ActivityEvents",
                column: "MatterId",
                principalTable: "Matters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
