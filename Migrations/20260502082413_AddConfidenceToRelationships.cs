using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GeoNexusApi.Migrations
{
    /// <inheritdoc />
    public partial class AddConfidenceToRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Confidence",
                table: "Relationships",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Confidence",
                table: "Relationships");
        }
    }
}
