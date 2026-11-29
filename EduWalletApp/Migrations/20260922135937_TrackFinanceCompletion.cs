using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduWalletApp.Migrations
{
    /// <inheritdoc />
    public partial class TrackFinanceCompletion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsReceived",
                table: "IncomeSources",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsCompleted",
                table: "Expenses",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsReceived",
                table: "IncomeSources");

            migrationBuilder.DropColumn(
                name: "IsCompleted",
                table: "Expenses");
        }
    }
}
