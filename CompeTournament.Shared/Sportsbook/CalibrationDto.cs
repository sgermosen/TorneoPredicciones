namespace CompeTournament.Shared.Sportsbook
{
    using System.Collections.Generic;

    public class CalibrationDto
    {
        public int Events { get; set; }

        public int Markets { get; set; }

        public int Selections { get; set; }

        public double Skill { get; set; }

        public double AverageGap { get; set; }

        public List<CalibrationBucketDto> Buckets { get; set; }

        public List<string> Sports { get; set; }
    }

    public class CalibrationBucketDto
    {
        public double From { get; set; }

        public double To { get; set; }

        public int Selections { get; set; }

        public double Expected { get; set; }

        public double Observed { get; set; }

        public double Low { get; set; }

        public double High { get; set; }

        public bool IsWithinRange => Observed >= Low && Observed <= High;
    }
}
