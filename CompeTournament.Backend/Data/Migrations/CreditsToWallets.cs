namespace CompeTournament.Backend.Data.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public static class CreditsToWallets
    {
        public static void Run(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "INSERT INTO Wallets (ApplicationUserId, Kind, ScopeId, Balance, Version, CreatedAt) " +
                "SELECT gu.ApplicationUserId, 2, gu.GroupId, gu.Credits, 0, COALESCE(gu.CreatedAt, CURRENT_TIMESTAMP) FROM GroupUsers gu " +
                "WHERE gu.ApplicationUserId IS NOT NULL AND (gu.Credits <> 0 OR EXISTS (SELECT 1 FROM CreditTransactions ct WHERE ct.GroupUserId = gu.Id))");

            migrationBuilder.Sql(
                "INSERT INTO WalletEntries (WalletId, Amount, BalanceAfter, Reason, CreatedAt, CreatedBy) " +
                "SELECT w.Id, ct.Amount, ct.BalanceAfter, COALESCE(ct.Reason, 'AdminAdjustment'), COALESCE(ct.CreatedAt, CURRENT_TIMESTAMP), ct.CreatedBy " +
                "FROM CreditTransactions ct JOIN GroupUsers gu ON gu.Id = ct.GroupUserId " +
                "JOIN Wallets w ON w.ApplicationUserId = gu.ApplicationUserId AND w.Kind = 2 AND w.ScopeId = gu.GroupId ORDER BY ct.Id");

            migrationBuilder.Sql(
                "INSERT INTO WalletEntries (WalletId, Amount, BalanceAfter, Reason, CreatedAt) " +
                "SELECT w.Id, w.Balance - COALESCE(s.Total, 0), w.Balance, 'AdminAdjustment', CURRENT_TIMESTAMP FROM Wallets w " +
                "LEFT JOIN (SELECT WalletId, SUM(Amount) AS Total FROM WalletEntries GROUP BY WalletId) s ON s.WalletId = w.Id " +
                "WHERE w.Balance <> COALESCE(s.Total, 0)");

            migrationBuilder.Sql(
                "UPDATE TournamentTypes SET Name = 'Por posiciones (caballos, autos, ciclismo)' WHERE Name LIKE 'Por posiciones%loter%'");
        }
    }
}
