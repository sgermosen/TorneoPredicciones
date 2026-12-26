namespace CompeTournament.Shared.Tournaments
{
    using CompeTournament.Shared.Groups;

    public class GroupDto
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Requirements { get; set; }

        public string Logo { get; set; }

        public string TournamentTypeName { get; set; }

        public int MembersCount { get; set; }

        public bool IsMember { get; set; }

        public bool IsAccepted { get; set; }

        public bool IsPublic { get; set; }

        public GroupJoinMode JoinMode { get; set; }

        public GroupRole? MyRole { get; set; }

        public int MyPoints { get; set; }
    }
}
