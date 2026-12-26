namespace CompeTournament.Backend.Helpers
{
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Shared.Tournaments;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    public class PredictionService : IPredictionService
    {
        private readonly ApplicationDbContext _context;
        private readonly IGroupAccessService _groupAccess;
        private readonly TimeProvider _clock;

        public PredictionService(ApplicationDbContext context, IGroupAccessService groupAccess, TimeProvider clock)
        {
            _context = context;
            _groupAccess = groupAccess;
            _clock = clock;
        }

        public async Task<ServiceResult<PredictionDto>> SaveAsync(string userId, PredictionRequest request)
        {
            var match = await _context.Matches
                .Include(m => m.Group)
                .FirstOrDefaultAsync(m => m.Id == request.MatchId);
            if (match == null)
            {
                return ServiceResult<PredictionDto>.Fail(ServiceError.NotFound, "El partido no existe.");
            }

            var member = await _groupAccess.GetActiveMemberAsync(match.GroupId, userId);
            if (member == null)
            {
                return ServiceResult<PredictionDto>.Fail(ServiceError.Forbidden, "Solo los miembros aprobados del torneo pueden predecir.");
            }

            if (!match.AcceptsPredictions(match.Group.PredictionCutoffMinutes, _clock.GetUtcNow().UtcDateTime))
            {
                return ServiceResult<PredictionDto>.Fail(ServiceError.Invalid, "Este partido ya no admite predicciones.");
            }

            var prediction = await _context.Predictions
                .FirstOrDefaultAsync(p => p.MatchId == request.MatchId && p.CreatedBy == userId);

            if (prediction == null)
            {
                if (match.Group.CreditsEnabled && match.Group.PredictionCost > 0)
                {
                    if (member.Credits < match.Group.PredictionCost)
                    {
                        return ServiceResult<PredictionDto>.Fail(ServiceError.Invalid, "No tienes suficientes fichas para predecir en este torneo.");
                    }

                    member.Credits -= match.Group.PredictionCost;
                    _context.CreditTransactions.Add(new CreditTransaction
                    {
                        GroupUserId = member.Id,
                        Amount = -match.Group.PredictionCost,
                        BalanceAfter = member.Credits,
                        Reason = "Spent"
                    });
                }

                prediction = new Prediction { MatchId = request.MatchId };
                _context.Predictions.Add(prediction);
            }

            prediction.LocalPoints = request.LocalPoints;
            prediction.VisitorPoints = request.VisitorPoints;
            prediction.IsBanker = request.IsBanker;

            if (request.IsBanker)
            {
                await ClearOtherBankersAsync(userId, match);
            }

            await _context.SaveChangesAsync();

            return ServiceResult<PredictionDto>.Ok(prediction.ToDto());
        }

        private async Task ClearOtherBankersAsync(string userId, Match match)
        {
            var others = await _context.Predictions
                .Where(p => p.CreatedBy == userId
                    && p.MatchId != match.Id
                    && p.Match.GroupId == match.GroupId
                    && p.Match.StatusId == MatchRules.Open
                    && p.IsBanker)
                .ToListAsync();

            foreach (var other in others)
            {
                other.IsBanker = false;
            }
        }
    }
}
