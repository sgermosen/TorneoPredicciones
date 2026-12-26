using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CompeTournament.Backend.Data.Migrations.SqlServer
{
    public partial class Plays : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Plays",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApplicationUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    Product = table.Column<int>(type: "int", nullable: false),
                    Reference = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Wallet = table.Column<int>(type: "int", nullable: false),
                    ScopeId = table.Column<int>(type: "int", nullable: false),
                    GroupId = table.Column<int>(type: "int", nullable: true),
                    SportEventId = table.Column<int>(type: "int", nullable: true),
                    SportCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Staked = table.Column<long>(type: "bigint", nullable: false),
                    Returned = table.Column<long>(type: "bigint", nullable: false),
                    Odds = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    Legs = table.Column<int>(type: "int", nullable: false),
                    IsLive = table.Column<bool>(type: "bit", nullable: false),
                    Outcome = table.Column<int>(type: "int", nullable: false),
                    PlacedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ClosedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Revision = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Plays", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Plays_Groups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "Groups",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Plays_SportEvents_SportEventId",
                        column: x => x.SportEventId,
                        principalTable: "SportEvents",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Plays_Users_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Plays_ApplicationUserId_ClosedAt",
                table: "Plays",
                columns: new[] { "ApplicationUserId", "ClosedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Plays_ApplicationUserId_PlacedAt",
                table: "Plays",
                columns: new[] { "ApplicationUserId", "PlacedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Plays_GroupId_ClosedAt",
                table: "Plays",
                columns: new[] { "GroupId", "ClosedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Plays_Product_PlacedAt",
                table: "Plays",
                columns: new[] { "Product", "PlacedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Plays_Reference_ApplicationUserId",
                table: "Plays",
                columns: new[] { "Reference", "ApplicationUserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Plays_SportEventId",
                table: "Plays",
                column: "SportEventId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Plays");
        }
    }
}
