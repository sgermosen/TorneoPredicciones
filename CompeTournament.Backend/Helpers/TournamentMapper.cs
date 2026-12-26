namespace CompeTournament.Backend.Helpers
{
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Shared.Tournaments;
    using System;

    public static class TournamentMapper
    {
        public static MatchDto ToDto(this Match match, Prediction prediction, int cutoffMinutes, DateTime now)
        {
            return new MatchDto
            {
                Id = match.Id,
                DateTime = match.DateTime,
                ClosesAt = match.ClosesAt(cutoffMinutes),
                GroupId = match.GroupId,
                TournamentId = match.TournamentId,
                LocalId = match.LocalId,
                LocalName = match.Local?.Name,
                LocalInitials = match.Local?.Initials,
                LocalPictureUrl = match.Local?.PictureUrl,
                VisitorId = match.VisitorId,
                VisitorName = match.Visitor?.Name,
                VisitorInitials = match.Visitor?.Initials,
                VisitorPictureUrl = match.Visitor?.PictureUrl,
                LocalPoints = match.LocalPoints,
                VisitorPoints = match.VisitorPoints,
                StatusId = match.StatusId,
                StatusName = match.Status?.Name,
                IsOpen = match.AcceptsPredictions(cutoffMinutes, now),
                MyPrediction = prediction?.ToDto()
            };
        }

        public static PredictionDto ToDto(this Prediction prediction)
        {
            return new PredictionDto
            {
                Id = prediction.Id,
                MatchId = prediction.MatchId,
                LocalPoints = prediction.LocalPoints,
                VisitorPoints = prediction.VisitorPoints,
                IsBanker = prediction.IsBanker,
                AdquiredPoints = prediction.AdquiredPoints
            };
        }

        public static StandingDto ToDto(this Team team)
        {
            return new StandingDto
            {
                TeamId = team.Id,
                Position = team.Position,
                Name = team.Name,
                Initials = team.Initials,
                PictureUrl = team.PictureUrl,
                MatchesPlayed = team.MatchesPlayed,
                MatchesWon = team.MatchesWon,
                MatchesTied = team.MatchesTied,
                MatchesLost = team.MatchesLost,
                FavorPoints = team.FavorPoints,
                AgainstPoints = team.AgainstPoints,
                CumulativePoints = team.CumulativePoints
            };
        }
    }
}
