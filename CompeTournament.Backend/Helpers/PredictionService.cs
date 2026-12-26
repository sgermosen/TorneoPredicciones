namespace CompeTournament.Backend.Helpers
{
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Backend.Groups;
    using CompeTournament.Backend.Wallets;
    using CompeTournament.Shared.Tournaments;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    public class PredictionService : IPredictionService
    {
        private readonly ApplicationDbContext _context;
        private readonly IGroupAccessService _groupAccess;
        private readonly IGroupCreditsService _credits;
        private readonly ITransactionRunner _transactions;
        private readonly TimeProvider _clock;

        public PredictionService(
            ApplicationDbContext context,
            IGroupAccessService groupAccess,
            IGroupCreditsService credits,
            ITransactionRunner transactions,
            TimeProvider clock)
        {
            _context = context;
            _groupAccess = groupAccess;
            _credits = credits;
            _transactions = transactions;
            _clock = clock;
        }

        public Task<ServiceResult<PredictionDto>> SaveAsync(string userId, PredictionRequest request) =>
            _transactions.RunAsync(() => SaveCoreAsync(userId, request));

        private async Task<ServiceResult<PredictionDto>> SaveCoreAsync(string userId, PredictionRequest request)
        {
            var match = await _context.Matches
                .Include(m => m.Group)
                .FirstOrDefaultAsync(m => m.Id == request.MatchId);
            if (match == null)
            {
                return ServiceResult<PredictionDto>.Fail(ServiceError.NotFound, "El partido no existe.");
            }

            var member = await _groupAccess.GetActiveMemberAsync(match.GroupId, userId);
            if (member == null || !await _groupAccess.CanPlayAsync(match.GroupId, userId))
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
                    var payment = await _credits.PostAsync(match.GroupId, userId, new WalletMovement
                    {
                        Amount = -match.Group.PredictionCost,
                        Reason = WalletReasons.Spent,
                        Reference = $"match:{match.Id}",
                        Key = $"prediction:{match.Id}:{userId}"
                    });
                    if (!payment.Succeeded)
                    {
                        return ServiceResult<PredictionDto>.Fail(ServiceError.Invalid, "No tienes suficientes fichas para predecir en este torneo.");
                    }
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
