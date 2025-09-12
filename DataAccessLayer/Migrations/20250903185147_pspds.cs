using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MovieFinalProject.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class pspds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PricingFeatures_PricingPlans_PricingPlanId",
                table: "PricingFeatures");

            migrationBuilder.AlterColumn<int>(
                name: "PricingPlanId",
                table: "PricingFeatures",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "PlanId",
                table: "PricingFeatures",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_PricingFeatures_PricingPlans_PricingPlanId",
                table: "PricingFeatures",
                column: "PricingPlanId",
                principalTable: "PricingPlans",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PricingFeatures_PricingPlans_PricingPlanId",
                table: "PricingFeatures");

            migrationBuilder.DropColumn(
                name: "PlanId",
                table: "PricingFeatures");

            migrationBuilder.AlterColumn<int>(
                name: "PricingPlanId",
                table: "PricingFeatures",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_PricingFeatures_PricingPlans_PricingPlanId",
                table: "PricingFeatures",
                column: "PricingPlanId",
                principalTable: "PricingPlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
