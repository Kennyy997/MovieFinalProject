using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MovieFinalProject.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class modo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Genres_Actors_ActorId",
                table: "Genres");

            migrationBuilder.DropForeignKey(
                name: "FK_Genres_Sliders_SliderId",
                table: "Genres");

            migrationBuilder.DropIndex(
                name: "IX_Genres_ActorId",
                table: "Genres");

            migrationBuilder.DropIndex(
                name: "IX_Genres_SliderId",
                table: "Genres");

            migrationBuilder.DropColumn(
                name: "GenreId",
                table: "Movies");

            migrationBuilder.DropColumn(
                name: "ActorId",
                table: "Genres");

            migrationBuilder.DropColumn(
                name: "SliderId",
                table: "Genres");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GenreId",
                table: "Movies",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ActorId",
                table: "Genres",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SliderId",
                table: "Genres",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Genres_ActorId",
                table: "Genres",
                column: "ActorId");

            migrationBuilder.CreateIndex(
                name: "IX_Genres_SliderId",
                table: "Genres",
                column: "SliderId");

            migrationBuilder.AddForeignKey(
                name: "FK_Genres_Actors_ActorId",
                table: "Genres",
                column: "ActorId",
                principalTable: "Actors",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Genres_Sliders_SliderId",
                table: "Genres",
                column: "SliderId",
                principalTable: "Sliders",
                principalColumn: "Id");
        }
    }
}
