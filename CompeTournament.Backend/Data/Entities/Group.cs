using CompeTournament.Backend.Helpers;
using CompeTournament.Shared.Groups;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CompeTournament.Backend.Data.Entities
{
    public class Group : AuditEntity, IBaseEntity
    {
        public string Requirements { get; set; }

        public bool IsPublic { get; set; }

        public GroupJoinMode JoinMode { get; set; }

        public DateTime? ArchivedAt { get; set; }

        public bool CreditsEnabled { get; set; }

        public int InitialCredits { get; set; }

        public int PredictionCost { get; set; }

        public int PredictionCutoffMinutes { get; set; }

        [StringLength(12)]
        public string InviteCode { get; set; }

        [DataType(DataType.ImageUrl)]
        public string Logo { get; set; }

        public int TournamentTypeId { get; set; }
        [ForeignKey("TournamentTypeId")]
        public TournamentType TournamentType { get; set; }

        public ICollection<League> Leagues { get; set; }

        public ICollection<Match> Matches { get; set; }

        public ICollection<GroupUser> GroupUsers { get; set; }


    }
}