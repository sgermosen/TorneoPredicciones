using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CompeTournament.Backend.Data.Migrations.Sqlite
{
    public partial class GroupRules : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            DuplicateCleanup.Run(migrationBuilder);

            migrationBuilder.DropIndex(
                name: "IX_Predictions_MatchId",
                table: "Predictions");

            migrationBuilder.DropIndex(
                name: "IX_GroupUsers_GroupId",
                table: "GroupUsers");

            migrationBuilder.AddColumn<int>(
                name: "PredictionCutoffMinutes",
                table: "Groups",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Predictions_MatchId_CreatedBy",
                table: "Predictions",
                columns: new[] { "MatchId", "CreatedBy" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GroupUsers_GroupId_ApplicationUserId",
                table: "GroupUsers",
                columns: new[] { "GroupId", "ApplicationUserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Groups_InviteCode",
                table: "Groups",
                column: "InviteCode",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Predictions_MatchId_CreatedBy",
                table: "Predictions");

            migrationBuilder.DropIndex(
                name: "IX_GroupUsers_GroupId_ApplicationUserId",
                table: "GroupUsers");

            migrationBuilder.DropIndex(
                name: "IX_Groups_InviteCode",
                table: "Groups");

            migrationBuilder.DropColumn(
                name: "PredictionCutoffMinutes",
                table: "Groups");

            migrationBuilder.CreateIndex(
                name: "IX_Predictions_MatchId",
                table: "Predictions",
                column: "MatchId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupUsers_GroupId",
                table: "GroupUsers",
                column: "GroupId");
        }
    }
}
