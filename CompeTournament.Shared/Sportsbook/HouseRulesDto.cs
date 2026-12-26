namespace CompeTournament.Shared.Sportsbook
{
    using System.Collections.Generic;

    public class HouseRulesDto
    {
        public string Sport { get; set; }

        public string Name { get; set; }

        public List<HouseRuleDto> Rules { get; set; }

        public List<DeductionDto> Deductions { get; set; } = new List<DeductionDto>();

        public List<TeaserPayoutDto> Teasers { get; set; } = new List<TeaserPayoutDto>();
    }

    public class HouseRuleDto
    {
        public string Title { get; set; }

        public string Text { get; set; }
    }

    public class DeductionDto
    {
        public decimal MaxOdds { get; set; }

        public int Percent { get; set; }
    }

    public class TeaserPayoutDto
    {
        public decimal Points { get; set; }

        public Dictionary<int, decimal> Odds { get; set; }
    }
}
