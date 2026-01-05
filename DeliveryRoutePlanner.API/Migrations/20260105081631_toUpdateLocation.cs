using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeliveryRoutePlanner.API.Migrations
{
    /// <inheritdoc />
    public partial class toUpdateLocation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "Locations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Type",
                table: "Locations");
        }
    }
}
