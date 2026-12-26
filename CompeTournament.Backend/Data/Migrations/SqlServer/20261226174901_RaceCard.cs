using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CompeTournament.Backend.Data.Migrations.SqlServer
{
    public partial class RaceCard : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Conditions",
                table: "SportEvents",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Distance",
                table: "SportEvents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Surface",
                table: "SportEvents",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SuspendReason",
                table: "SportEvents",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Equipment",
                table: "EventEntrants",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Excluded",
                table: "EventEntrants",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Gate",
                table: "EventEntrants",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Interest",
                table: "EventEntrants",
                type: "nvarchar(4)",
                maxLength: 4,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Jockey",
                table: "EventEntrants",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Trainer",
                table: "EventEntrants",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Weight",
                table: "EventEntrants",
                type: "decimal(6,2)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Conditions",
                table: "SportEvents");

            migrationBuilder.DropColumn(
                name: "Distance",
                table: "SportEvents");

            migrationBuilder.DropColumn(
                name: "Surface",
                table: "SportEvents");

            migrationBuilder.DropColumn(
                name: "SuspendReason",
                table: "SportEvents");

            migrationBuilder.DropColumn(
                name: "Equipment",
                table: "EventEntrants");

            migrationBuilder.DropColumn(
                name: "Excluded",
                table: "EventEntrants");

            migrationBuilder.DropColumn(
                name: "Gate",
                table: "EventEntrants");

            migrationBuilder.DropColumn(
                name: "Interest",
                table: "EventEntrants");

            migrationBuilder.DropColumn(
                name: "Jockey",
                table: "EventEntrants");

            migrationBuilder.DropColumn(
                name: "Trainer",
                table: "EventEntrants");

            migrationBuilder.DropColumn(
                name: "Weight",
                table: "EventEntrants");
        }
    }
}
