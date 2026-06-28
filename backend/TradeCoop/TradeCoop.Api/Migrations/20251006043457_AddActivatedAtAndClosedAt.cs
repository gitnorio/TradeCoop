using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradeCoop.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddActivatedAtAndClosedAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ClosedAt",
                table: "Signals",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClosedAt",
                table: "Signals");
        }
    }
}
