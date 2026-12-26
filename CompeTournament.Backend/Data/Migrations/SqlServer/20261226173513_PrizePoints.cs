using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CompeTournament.Backend.Data.Migrations.SqlServer
{
    public partial class PrizePoints : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CostCredits",
                table: "Redemptions",
                newName: "CostPoints");

            migrationBuilder.RenameColumn(
                name: "CostCredits",
                table: "RedemptionItems",
                newName: "CostPoints");

            EarnedPoints.Run(migrationBuilder);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CostPoints",
                table: "Redemptions",
                newName: "CostCredits");

            migrationBuilder.RenameColumn(
                name: "CostPoints",
                table: "RedemptionItems",
                newName: "CostCredits");
        }
    }
}
