namespace CompeTournament.Backend.Data.Migrations
{
    using Microsoft.EntityFrameworkCore.Migrations;

    public static class GroupOwners
    {
        public static void Run(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "UPDATE GroupUsers SET Role = 5 WHERE IsAccepted = 1 AND IsBlocked = 0 " +
                "AND ApplicationUserId = (SELECT g.CreatedBy FROM Groups g WHERE g.Id = GroupUsers.GroupId)");

            migrationBuilder.Sql(
                "UPDATE GroupUsers SET Role = 5 WHERE Id IN (SELECT MIN(Id) FROM GroupUsers WHERE IsAccepted = 1 AND IsBlocked = 0 " +
                "AND GroupId NOT IN (SELECT GroupId FROM GroupUsers WHERE Role = 5) GROUP BY GroupId)");
        }
    }
}
