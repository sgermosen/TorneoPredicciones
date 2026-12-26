namespace CompeTournament.Backend.Groups
{
    using CompeTournament.Shared.Groups;

    public enum GroupPermission
    {
        Play,
        Moderate,
        Settle,
        Manage,
        Own
    }

    public static class GroupPermissions
    {
        public static bool Allows(this GroupRole role, GroupPermission permission)
        {
            return permission switch
            {
                GroupPermission.Play => role != GroupRole.Spectator,
                GroupPermission.Moderate => role == GroupRole.Moderator || role >= GroupRole.Admin,
                GroupPermission.Settle => role == GroupRole.Referee || role >= GroupRole.Admin,
                GroupPermission.Manage => role >= GroupRole.Admin,
                _ => role == GroupRole.Owner
            };
        }

        public static string Label(this GroupRole role)
        {
            return role switch
            {
                GroupRole.Owner => "Dueño",
                GroupRole.Admin => "Organizador",
                GroupRole.Referee => "Árbitro",
                GroupRole.Moderator => "Moderador",
                GroupRole.Spectator => "Espectador",
                _ => "Miembro"
            };
        }
    }
}
