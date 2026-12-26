namespace CompeTournament.Backend.Data.Entities
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class GroupBettingRules
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int GroupId { get; set; }

        [ForeignKey("GroupId")]
        public Group Group { get; set; }

        public bool Enabled { get; set; }

        public bool OfficialEvents { get; set; } = true;

        public bool LiveEnabled { get; set; } = true;

        public bool CashOutEnabled { get; set; } = true;

        public bool EarlyPayoutEnabled { get; set; }

        public bool DominicanParlay { get; set; }

        public bool HideBetsUntilStart { get; set; } = true;

        public long MinStake { get; set; } = 1;

        public long MaxStake { get; set; } = 5000;

        public long MaxPayout { get; set; } = 500000;

        public int WeeklyRefill { get; set; }

        public int Version { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
