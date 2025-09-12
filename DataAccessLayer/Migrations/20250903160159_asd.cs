using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MovieFinalProject.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class asd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Movies_ExpectedMovies_ExpectedMoviesId",
                table: "Movies");

            migrationBuilder.DropIndex(
                name: "IX_Movies_ExpectedMoviesId",
                table: "Movies");

            migrationBuilder.DropColumn(
                name: "ExpectedMoviesId",
                table: "Movies");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ExpectedMoviesId",
                table: "Movies",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Movies_ExpectedMoviesId",
                table: "Movies",
                column: "ExpectedMoviesId");

            migrationBuilder.AddForeignKey(
                name: "FK_Movies_ExpectedMovies_ExpectedMoviesId",
                table: "Movies",
                column: "ExpectedMoviesId",
                principalTable: "ExpectedMovies",
                principalColumn: "Id");
        }
    }
}
