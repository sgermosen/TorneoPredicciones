using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CompeTournament.Backend.Data.Migrations.Sqlite
{
    public partial class Bets : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Bets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Code = table.Column<string>(type: "TEXT", maxLength: 12, nullable: false),
                    ApplicationUserId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: false),
                    RequestId = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                    WalletId = table.Column<int>(type: "INTEGER", nullable: false),
                    GroupId = table.Column<int>(type: "INTEGER", nullable: true),
                    ContestEntryId = table.Column<int>(type: "INTEGER", nullable: true),
                    Kind = table.Column<int>(type: "INTEGER", nullable: false),
                    Folds = table.Column<string>(type: "TEXT", maxLength: 60, nullable: true),
                    Lines = table.Column<int>(type: "INTEGER", nullable: false),
                    StakePerLine = table.Column<long>(type: "INTEGER", nullable: false),
                    Stake = table.Column<long>(type: "INTEGER", nullable: false),
                    Odds = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    BoostPercent = table.Column<decimal>(type: "decimal(6,2)", nullable: false),
                    TeaserPoints = table.Column<decimal>(type: "decimal(4,1)", nullable: false),
                    ContinueOnTie = table.Column<bool>(type: "INTEGER", nullable: false),
                    PotentialPayout = table.Column<long>(type: "INTEGER", nullable: false),
                    MaxPayout = table.Column<long>(type: "INTEGER", nullable: false),
                    ActiveShare = table.Column<decimal>(type: "decimal(9,6)", nullable: false),
                    SettledPayout = table.Column<long>(type: "INTEGER", nullable: false),
                    CashedOut = table.Column<long>(type: "INTEGER", nullable: false),
                    AutoCashOutAt = table.Column<long>(type: "INTEGER", nullable: true),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    VoucherKind = table.Column<int>(type: "INTEGER", nullable: true),
                    VoucherValue = table.Column<long>(type: "INTEGER", nullable: false),
                    IsLive = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsShared = table.Column<bool>(type: "INTEGER", nullable: false),
                    CopiedFromBetId = table.Column<int>(type: "INTEGER", nullable: true),
                    PlacedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    SettledAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    SettlementCount = table.Column<int>(type: "INTEGER", nullable: false),
                    Version = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bets_Bets_CopiedFromBetId",
                        column: x => x.CopiedFromBetId,
                        principalTable: "Bets",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Bets_Groups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "Groups",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Bets_Users_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bets_Wallets_WalletId",
                        column: x => x.WalletId,
                        principalTable: "Wallets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GroupBettingRules",
                columns: table => new
                {
                    GroupId = table.Column<int>(type: "INTEGER", nullable: false),
                    Enabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    OfficialEvents = table.Column<bool>(type: "INTEGER", nullable: false),
                    LiveEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    CashOutEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    EarlyPayoutEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    DominicanParlay = table.Column<bool>(type: "INTEGER", nullable: false),
                    HideBetsUntilStart = table.Column<bool>(type: "INTEGER", nullable: false),
                    MinStake = table.Column<long>(type: "INTEGER", nullable: false),
                    MaxStake = table.Column<long>(type: "INTEGER", nullable: false),
                    MaxPayout = table.Column<long>(type: "INTEGER", nullable: false),
                    WeeklyRefill = table.Column<int>(type: "INTEGER", nullable: false),
                    Version = table.Column<int>(type: "INTEGER", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupBettingRules", x => x.GroupId);
                    table.ForeignKey(
                        name: "FK_GroupBettingRules_Groups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "Groups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BetLegs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    BetId = table.Column<int>(type: "INTEGER", nullable: false),
                    Order = table.Column<int>(type: "INTEGER", nullable: false),
                    SelectionId = table.Column<int>(type: "INTEGER", nullable: false),
                    SportEventId = table.Column<int>(type: "INTEGER", nullable: false),
                    Odds = table.Column<decimal>(type: "decimal(12,6)", nullable: false),
                    Line = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    IsBanker = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsLive = table.Column<bool>(type: "INTEGER", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    Share = table.Column<decimal>(type: "decimal(9,6)", nullable: false),
                    Deduction = table.Column<int>(type: "INTEGER", nullable: false),
                    EarlyPaid = table.Column<bool>(type: "INTEGER", nullable: false),
                    ListedStarters = table.Column<string>(type: "TEXT", maxLength: 130, nullable: true),
                    EventName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    MarketName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    SelectionName = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BetLegs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BetLegs_Bets_BetId",
                        column: x => x.BetId,
                        principalTable: "Bets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BetLegs_Selections_SelectionId",
                        column: x => x.SelectionId,
                        principalTable: "Selections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BetLegs_SportEvents_SportEventId",
                        column: x => x.SportEventId,
                        principalTable: "SportEvents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Vouchers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ApplicationUserId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: false),
                    Kind = table.Column<int>(type: "INTEGER", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Value = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    MinOdds = table.Column<decimal>(type: "decimal(12,6)", nullable: false),
                    MinLegs = table.Column<int>(type: "INTEGER", nullable: false),
                    MaxStake = table.Column<long>(type: "INTEGER", nullable: false),
                    IdempotencyKey = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UsedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    BetId = table.Column<int>(type: "INTEGER", nullable: true),
                    Version = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vouchers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Vouchers_Bets_BetId",
                        column: x => x.BetId,
                        principalTable: "Bets",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Vouchers_Users_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BetLegs_BetId",
                table: "BetLegs",
                column: "BetId");

            migrationBuilder.CreateIndex(
                name: "IX_BetLegs_SelectionId",
                table: "BetLegs",
                column: "SelectionId");

            migrationBuilder.CreateIndex(
                name: "IX_BetLegs_SportEventId_Status",
                table: "BetLegs",
                columns: new[] { "SportEventId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Bets_ApplicationUserId_RequestId",
                table: "Bets",
                columns: new[] { "ApplicationUserId", "RequestId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bets_ApplicationUserId_Status_PlacedAt",
                table: "Bets",
                columns: new[] { "ApplicationUserId", "Status", "PlacedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Bets_Code",
                table: "Bets",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bets_ContestEntryId",
                table: "Bets",
                column: "ContestEntryId");

            migrationBuilder.CreateIndex(
                name: "IX_Bets_CopiedFromBetId",
                table: "Bets",
                column: "CopiedFromBetId");

            migrationBuilder.CreateIndex(
                name: "IX_Bets_GroupId_PlacedAt",
                table: "Bets",
                columns: new[] { "GroupId", "PlacedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Bets_WalletId",
                table: "Bets",
                column: "WalletId");

            migrationBuilder.CreateIndex(
                name: "IX_Vouchers_ApplicationUserId_UsedAt_ExpiresAt",
                table: "Vouchers",
                columns: new[] { "ApplicationUserId", "UsedAt", "ExpiresAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Vouchers_BetId",
                table: "Vouchers",
                column: "BetId");

            migrationBuilder.CreateIndex(
                name: "IX_Vouchers_IdempotencyKey",
                table: "Vouchers",
                column: "IdempotencyKey",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BetLegs");

            migrationBuilder.DropTable(
                name: "GroupBettingRules");

            migrationBuilder.DropTable(
                name: "Vouchers");

            migrationBuilder.DropTable(
                name: "Bets");
        }
    }
}
