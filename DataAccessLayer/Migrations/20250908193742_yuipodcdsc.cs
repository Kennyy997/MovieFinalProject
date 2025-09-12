using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MovieFinalProject.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class yuipodcdsc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Biography",
                table: "Actors",
                newName: "Heigh");

            migrationBuilder.AddColumn<string>(
                name: "Career",
                table: "Actors",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Career",
                table: "Actors");

            migrationBuilder.RenameColumn(
                name: "Heigh",
                table: "Actors",
                newName: "Biography");
        }
    }
}
