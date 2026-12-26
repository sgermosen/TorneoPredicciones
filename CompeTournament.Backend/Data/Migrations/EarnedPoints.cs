namespace CompeTournament.Backend.Data.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public static class EarnedPoints
    {
        public static void Run(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "INSERT INTO Wallets (ApplicationUserId, Kind, ScopeId, Balance, Version, CreatedAt) " +
                "SELECT gu.ApplicationUserId, 5, gu.GroupId, gu.Points + COALESCE(r.Total, 0), 0, CURRENT_TIMESTAMP FROM GroupUsers gu " +
                "LEFT JOIN (SELECT w.ApplicationUserId, w.ScopeId, SUM(e.Amount) AS Total FROM Wallets w JOIN WalletEntries e ON e.WalletId = w.Id " +
                "WHERE w.Kind = 2 AND e.Reason IN ('Redeemed', 'Refund') GROUP BY w.ApplicationUserId, w.ScopeId) r " +
                "ON r.ApplicationUserId = gu.ApplicationUserId AND r.ScopeId = gu.GroupId " +
                "WHERE gu.ApplicationUserId IS NOT NULL AND gu.Points + COALESCE(r.Total, 0) > 0");

            migrationBuilder.Sql(
                "INSERT INTO WalletEntries (WalletId, Amount, BalanceAfter, Reason, Description, CreatedAt) " +
                "SELECT w.Id, w.Balance, w.Balance, 'Earned', 'Puntos acumulados', CURRENT_TIMESTAMP FROM Wallets w WHERE w.Kind = 5");
        }
    }
}
