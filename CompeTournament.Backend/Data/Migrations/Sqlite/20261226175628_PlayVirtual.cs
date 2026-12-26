using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CompeTournament.Backend.Data.Migrations.Sqlite
{
    public partial class PlayVirtual : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsVirtual",
                table: "Plays",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsVirtual",
                table: "Plays");
        }
    }
}
