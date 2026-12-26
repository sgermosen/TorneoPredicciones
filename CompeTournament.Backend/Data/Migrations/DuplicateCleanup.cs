namespace CompeTournament.Backend.Data.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public static class DuplicateCleanup
    {
        private const string FirstMembership =
            "SELECT MIN(first.Id) FROM GroupUsers first JOIN GroupUsers own ON own.GroupId = first.GroupId AND own.ApplicationUserId = first.ApplicationUserId WHERE own.Id = ";

        private const string KeptMemberships =
            "SELECT MIN(Id) FROM GroupUsers GROUP BY GroupId, ApplicationUserId";

        public static void Run(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "DELETE FROM Predictions WHERE CreatedBy IS NOT NULL AND Id NOT IN (SELECT MAX(Id) FROM Predictions GROUP BY MatchId, CreatedBy)");

            foreach (var table in new[] { "CreditTransactions", "Redemptions" })
            {
                migrationBuilder.Sql(
                    $"UPDATE {table} SET GroupUserId = ({FirstMembership}{table}.GroupUserId) WHERE GroupUserId NOT IN ({KeptMemberships})");
            }

            migrationBuilder.Sql(
                $"DELETE FROM GroupUsers WHERE ApplicationUserId IS NOT NULL AND Id NOT IN ({KeptMemberships})");

            migrationBuilder.Sql(
                "UPDATE Groups SET InviteCode = NULL WHERE InviteCode = '' OR Id NOT IN (SELECT MIN(Id) FROM Groups GROUP BY InviteCode)");
        }
    }
}
