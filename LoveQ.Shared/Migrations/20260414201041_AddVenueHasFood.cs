using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LoveQ.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddVenueHasFood : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "HasFood",
                table: "Venues",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HasFood",
                table: "Venues");
        }
    }
}
