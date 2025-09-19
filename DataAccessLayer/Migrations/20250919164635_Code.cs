using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MovieFinalProject.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class Code : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CurrentPlanId",
                table: "AspNetUsers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_CurrentPlanId",
                table: "AspNetUsers",
                column: "CurrentPlanId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_PricingPlans_CurrentPlanId",
                table: "AspNetUsers",
                column: "CurrentPlanId",
                principalTable: "PricingPlans",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_PricingPlans_CurrentPlanId",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_CurrentPlanId",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "CurrentPlanId",
                table: "AspNetUsers");
        }
    }
}
