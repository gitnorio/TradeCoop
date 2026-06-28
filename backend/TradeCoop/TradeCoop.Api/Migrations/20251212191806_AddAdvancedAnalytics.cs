using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradeCoop.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddAdvancedAnalytics : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AverageHoldTimeMinutes",
                table: "UserStats",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "AverageRiskReward",
                table: "UserStats",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "BestWinStreak",
                table: "UserStats",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "BuySignals",
                table: "UserStats",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "BuyWinRate",
                table: "UserStats",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "CurrentStreak",
                table: "UserStats",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "LargestLoss",
                table: "UserStats",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "LargestWin",
                table: "UserStats",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "SellSignals",
                table: "UserStats",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "SellWinRate",
                table: "UserStats",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalProfitLoss",
                table: "UserStats",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "WorstLossStreak",
                table: "UserStats",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ActivationPrice",
                table: "Signals",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClosePrice",
                table: "Signals",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HoldTimeMinutes",
                table: "Signals",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ProfitLossPoints",
                table: "Signals",
                type: "numeric",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AverageHoldTimeMinutes",
                table: "UserStats");

            migrationBuilder.DropColumn(
                name: "AverageRiskReward",
                table: "UserStats");

            migrationBuilder.DropColumn(
                name: "BestWinStreak",
                table: "UserStats");

            migrationBuilder.DropColumn(
                name: "BuySignals",
                table: "UserStats");

            migrationBuilder.DropColumn(
                name: "BuyWinRate",
                table: "UserStats");

            migrationBuilder.DropColumn(
                name: "CurrentStreak",
                table: "UserStats");

            migrationBuilder.DropColumn(
                name: "LargestLoss",
                table: "UserStats");

            migrationBuilder.DropColumn(
                name: "LargestWin",
                table: "UserStats");

            migrationBuilder.DropColumn(
                name: "SellSignals",
                table: "UserStats");

            migrationBuilder.DropColumn(
                name: "SellWinRate",
                table: "UserStats");

            migrationBuilder.DropColumn(
                name: "TotalProfitLoss",
                table: "UserStats");

            migrationBuilder.DropColumn(
                name: "WorstLossStreak",
                table: "UserStats");

            migrationBuilder.DropColumn(
                name: "ActivationPrice",
                table: "Signals");

            migrationBuilder.DropColumn(
                name: "ClosePrice",
                table: "Signals");

            migrationBuilder.DropColumn(
                name: "HoldTimeMinutes",
                table: "Signals");

            migrationBuilder.DropColumn(
                name: "ProfitLossPoints",
                table: "Signals");
        }
    }
}
