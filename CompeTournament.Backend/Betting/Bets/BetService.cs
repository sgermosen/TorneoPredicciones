namespace CompeTournament.Backend.Betting.Bets
{
    using CompeTournament.Backend.Betting.Catalog;
    using CompeTournament.Backend.Betting.Events;
    using CompeTournament.Backend.Betting.Pricing;
    using CompeTournament.Backend.Betting.Settlement;
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Backend.Helpers;
    using CompeTournament.Backend.Plays;
    using CompeTournament.Backend.Wallets;
    using CompeTournament.Shared.Betting;
    using CompeTournament.Shared.Bets;
    using CompeTournament.Shared.Notifications;
    using CompeTournament.Shared.Plays;
    using CompeTournament.Shared.Sportsbook;
    using CompeTournament.Shared.Wallets;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Options;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class BetService : IBetService, IOpenPlays
    {
        private readonly ApplicationDbContext _context;
        private readonly ITransactionRunner _transactions;
        private readonly IWalletService _wallets;
        private readonly ISlipBuilder _slips;
        private readonly IBetAccessService _access;
        private readonly LegGrader _grader;
        private readonly BuilderPricer _builder;
        private readonly IEnumerable<IBetListener> _listeners;
        private readonly IPlayRecorder _plays;
        private readonly INotificationService _notifications;
        private readonly ISportsbookNotifier _notifier;
        private readonly BettingOptions _options;
        private readonly TimeProvider _clock;

        public BetService(
            ApplicationDbContext context,
            ITransactionRunner transactions,
            IWalletService wallets,
            ISlipBuilder slips,
            IBetAccessService access,
            LegGrader grader,
            BuilderPricer builder,
            IEnumerable<IBetListener> listeners,
            IPlayRecorder plays,
            INotificationService notifications,
            ISportsbookNotifier notifier,
            IOptions<BettingOptions> options,
            TimeProvider clock)
        {
            _context = context;
            _transactions = transactions;
            _wallets = wallets;
            _slips = slips;
            _access = access;
            _grader = grader;
            _builder = builder;
            _listeners = listeners;
            _plays = plays;
            _notifications = notifications;
            _notifier = notifier;
            _options = options.Value;
            _clock = clock;
        }

        public async Task<SlipQuoteDto> QuoteAsync(string userId, SlipRequest request)
        {
            var quote = await _transactions.RunAsync(async () =>
                ServiceResult<SlipQuoteDto>.Ok(ToQuote(await _slips.BuildAsync(userId, request))));
            return quote.Value;
        }

        public async Task<ServiceResult<Bet>> PlaceAsync(string userId, SlipRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.RequestId))
            {
                request.RequestId = Guid.NewGuid().ToString("N");
            }

            var delay = await _slips.LiveDelayAsync(request);
            if (delay > 0)
            {
                await Task.Delay(TimeSpan.FromSeconds(delay), _clock);
            }

            var result = await _transactions.RunAsync(async () =>
            {
                var previous = await _context.Bets.Where(b => b.ApplicationUserId == userId && b.RequestId == request.RequestId).Select(b => b.Id).FirstOrDefaultAsync();
                if (previous != 0)
                {
                    return ServiceResult<Bet>.Ok(await LoadAsync(previous));
                }

                var draft = await _slips.BuildAsync(userId, request);
                if (request.Stake <= 0)
                {
                    draft.Reject(ProblemCodes.Stake, "Escribe cuántas fichas quieres jugar.");
                }

                if (draft.Problems.Count > 0)
                {
                    var problem = draft.Problems[0];
                    return ServiceResult<Bet>.Fail(problem.Code == ProblemCodes.OddsChanged ? ServiceError.Conflict : ServiceError.Invalid, problem.Message);
                }

                return await SaveAsync(draft);
            });

            if (result.Succeeded)
            {
                await _notifier.WalletChangedAsync(userId);
            }

            return result;
        }

        public async Task<ServiceResult> CancelAsync(string userId, string code)
        {
            var result = await _transactions.RunAsync(async () =>
            {
                var bet = await FindAsync(userId, code);
                if (bet == null)
                {
                    return ServiceResult.Fail(ServiceError.NotFound, "La jugada no existe.");
                }

                if (CanCancelUntil(bet) == null)
                {
                    return ServiceResult.Fail(ServiceError.Conflict, "Esa jugada ya no se puede anular.");
                }

                await RefundAsync(bet, "Jugada anulada");
                return ServiceResult.Ok();
            });

            if (result.Succeeded)
            {
                await _notifier.WalletChangedAsync(userId);
            }

            return result;
        }

        async Task IOpenPlays.CancelAsync(string userId, string reason)
        {
            await _transactions.RunAsync(async () =>
            {
                var bets = await Full().Where(b => b.ApplicationUserId == userId && b.Status == BetStatus.Open).ToListAsync();
                foreach (var bet in bets)
                {
                    await RefundAsync(bet, reason);
                }

                return ServiceResult.Ok();
            });
        }

        public async Task<ServiceResult<CashOutQuoteDto>> CashOutValueAsync(string userId, string code)
        {
            var bet = await FindAsync(userId, code);
            return bet == null
                ? ServiceResult<CashOutQuoteDto>.Fail(ServiceError.NotFound, "La jugada no existe.")
                : ServiceResult<CashOutQuoteDto>.Ok(await ValueAsync(bet));
        }

        public async Task<ServiceResult<Bet>> CashOutAsync(string userId, string code, CashOutRequest request)
        {
            var isLive = await _context.Bets.AnyAsync(b => b.Code == code && b.Legs.Any(l => l.SportEvent.Status == EventStatus.Live));
            if (isLive && _options.LiveDelaySeconds > 0)
            {
                await Task.Delay(TimeSpan.FromSeconds(_options.LiveDelaySeconds), _clock);
            }

            var result = await _transactions.RunAsync(async () =>
            {
                var bet = await FindAsync(userId, code);
                if (bet == null)
                {
                    return ServiceResult<Bet>.Fail(ServiceError.NotFound, "La jugada no existe.");
                }

                var quote = await ValueAsync(bet);
                if (!quote.Available)
                {
                    return ServiceResult<Bet>.Fail(ServiceError.Conflict, quote.Reason);
                }

                if (quote.Value < request.ExpectedValue)
                {
                    return ServiceResult<Bet>.Fail(ServiceError.Conflict, $"El valor cambió: ahora son {quote.Value:N0} fichas.");
                }

                return await CloseAsync(bet, quote.Value, request.Percent);
            });

            if (result.Succeeded)
            {
                await _notifier.WalletChangedAsync(userId);
            }

            return result;
        }

        public Task<ServiceResult> SetAutoCashOutAsync(string userId, string code, long? value)
        {
            return _transactions.RunAsync(async () =>
            {
                var bet = await FindAsync(userId, code);
                if (bet == null)
                {
                    return ServiceResult.Fail(ServiceError.NotFound, "La jugada no existe.");
                }

                if (value != null)
                {
                    var quote = await ValueAsync(bet);
                    if (!quote.Available || value >= quote.PotentialPayout)
                    {
                        return ServiceResult.Fail(ServiceError.Invalid, quote.Available ? "Elige un valor menor que el premio posible." : quote.Reason);
                    }
                }

                bet.AutoCashOutAt = value;
                bet.Version++;
                return ServiceResult.Ok();
            });
        }

        public async Task<ServiceResult<SlipRequest>> CopyAsync(string userId, string code)
        {
            var bet = await _access.VisibleTo(userId)
                .Include(b => b.Legs).ThenInclude(l => l.Selection).ThenInclude(s => s.Market)
                .Include(b => b.Legs).ThenInclude(l => l.SportEvent)
                .AsNoTracking()
                .AsSplitQuery()
                .FirstOrDefaultAsync(b => b.Code == code);
            if (bet == null)
            {
                return ServiceResult<SlipRequest>.Fail(ServiceError.NotFound, "La jugada no existe o es privada.");
            }

            var now = Now();
            var legs = bet.Legs
                .Where(l => l.SportEvent.Status == EventStatus.Live || (l.SportEvent.Status == EventStatus.Scheduled && l.SportEvent.StartsAt > now))
                .Where(l => l.Selection.Active && l.Selection.Market.Status == MarketStatus.Open)
                .OrderBy(l => l.Order)
                .Select(l => new SlipLegRequest { SelectionId = l.SelectionId, Odds = l.Selection.Odds, IsBanker = l.IsBanker })
                .ToList();
            if (legs.Count == 0)
            {
                return ServiceResult<SlipRequest>.Fail(ServiceError.Conflict, "Los eventos de esa jugada ya empezaron.");
            }

            var isComplete = legs.Count == bet.Legs.Count;
            return ServiceResult<SlipRequest>.Ok(new SlipRequest
            {
                Kind = isComplete ? bet.Kind : legs.Count == 1 ? BetKind.Single : BetKind.Combo,
                Folds = isComplete && bet.Kind == BetKind.System ? BetResolver.ParseFolds(bet.Folds).ToList() : new List<int>(),
                TeaserPoints = isComplete ? bet.TeaserPoints : 0,
                ContinueOnTie = bet.ContinueOnTie,
                Wallet = bet.GroupId != null ? WalletKind.Group : WalletKind.Personal,
                ScopeId = bet.GroupId ?? 0,
                Stake = bet.StakePerLine,
                Legs = legs,
                CopiedFrom = bet.Code
            });
        }

        public Task<Bet> LoadAsync(int betId) => Full().FirstOrDefaultAsync(b => b.Id == betId);

        public async Task SettleAsync(int betId)
        {
            Bet settled = null;
            var changed = 0L;
            await _transactions.RunAsync(async () =>
            {
                settled = null;
                var bet = await LoadAsync(betId);
                if (bet.Status == BetStatus.Cancelled || bet.Status == BetStatus.CashedOut)
                {
                    return ServiceResult.Ok();
                }

                await GradeAsync(bet);
                var resolution = BetResolver.Resolve(bet);
                if (resolution.Status == bet.Status && resolution.Payout == bet.SettledPayout)
                {
                    return ServiceResult.Ok();
                }

                var isCorrection = bet.SettlementCount > 0;
                changed = resolution.Payout - bet.SettledPayout;
                bet.Status = resolution.Status;
                bet.SettledPayout = resolution.Payout;
                bet.SettledAt = resolution.IsFinal ? Now() : null;
                bet.SettlementCount++;
                bet.Version++;
                await PayAsync(bet, changed, isCorrection);

                if (resolution.Status == BetStatus.Void)
                {
                    await RestoreVoucherAsync(bet);
                }

                if (resolution.IsFinal)
                {
                    await NotifyClosedAsync(bet);
                }

                settled = bet;
                return ServiceResult.Ok();
            });

            if (settled != null)
            {
                await AnnounceAsync(settled, changed);
            }
        }

        public async Task RunAutoCashOutAsync(int eventId)
        {
            var waiting = await _context.Bets
                .Where(b => b.Status == BetStatus.Open && b.AutoCashOutAt != null && b.Legs.Any(l => l.SportEventId == eventId))
                .Select(b => new { b.Id, b.ApplicationUserId })
                .ToListAsync();

            foreach (var item in waiting)
            {
                var closed = await _transactions.RunAsync(async () =>
                {
                    var bet = await LoadAsync(item.Id);
                    var quote = await ValueAsync(bet);
                    return quote.Available && quote.Value >= bet.AutoCashOutAt
                        ? await CloseAsync(bet, quote.Value, 100)
                        : ServiceResult<Bet>.Fail(ServiceError.Conflict, quote.Reason);
                });

                if (closed.Succeeded)
                {
                    await _notifier.WalletChangedAsync(item.ApplicationUserId);
                    await _notifications.NotifyAsync(item.ApplicationUserId, new NotificationMessage(
                        NotificationCategory.Bets,
                        $"Cerramos tu jugada {closed.Value.Code} en {closed.Value.CashedOut:N0} fichas, como pediste.",
                        $"bets/{closed.Value.Code}"));
                }
            }
        }

        public DateTime? CanCancelUntil(Bet bet)
        {
            var until = bet.PlacedAt.AddMinutes(_options.CancelMinutes);
            var now = Now();
            var isOpen = bet.Status == BetStatus.Open && !bet.IsLive && bet.ActiveShare == 1m && until > now;
            return isOpen && bet.Legs.All(l => l.SportEvent.Status == EventStatus.Scheduled && l.SportEvent.StartsAt > now && l.Selection.Odds <= l.Odds)
                ? until
                : null;
        }

        private async Task<ServiceResult<Bet>> SaveAsync(BetDraft draft)
        {
            var bet = draft.Bet;
            var wallet = await _wallets.GetAsync(draft.UserId, draft.Request.Wallet, draft.Request.ScopeId);
            bet.Wallet = wallet;
            bet.Code = BetCode.New();

            if (!string.IsNullOrWhiteSpace(draft.Request.CopiedFrom))
            {
                bet.CopiedFromBet = await _access.VisibleTo(draft.UserId).FirstOrDefaultAsync(b => b.Code == draft.Request.CopiedFrom);
            }

            _context.Bets.Add(bet);
            await _context.SaveChangesAsync();

            if (draft.Voucher != null)
            {
                draft.Voucher.UsedAt = Now();
                draft.Voucher.BetId = bet.Id;
                draft.Voucher.Version++;
            }

            if (!draft.IsFree)
            {
                var paid = await PostAsync(bet, -bet.Stake, WalletReasons.BetPlaced, BetMapper.KindName(bet), $"bet:{bet.Id}:stake");
                if (!paid.Succeeded)
                {
                    return ServiceResult<Bet>.From(paid);
                }
            }

            await _plays.OpenAsync(ToPlay(draft));
            foreach (var listener in _listeners)
            {
                await listener.PlacedAsync(bet);
            }

            return ServiceResult<Bet>.Ok(bet);
        }

        private async Task<ServiceResult<Bet>> CloseAsync(Bet bet, long value, int percent)
        {
            var part = percent / 100m;
            var paid = percent == 100 ? value : (long)Math.Floor(value * part);
            if (paid < 1)
            {
                return ServiceResult<Bet>.Fail(ServiceError.Invalid, "Esa parte vale menos de una ficha.");
            }

            bet.CashedOut += paid;
            bet.ActiveShare = Math.Round(bet.ActiveShare * (1 - part), 6);
            bet.PotentialPayout = (long)Math.Floor(bet.PotentialPayout * (1 - part));
            bet.Version++;
            if (percent == 100)
            {
                bet.Status = BetStatus.CashedOut;
                bet.SettledAt = Now();
                bet.AutoCashOutAt = null;
            }

            await PostAsync(bet, paid, WalletReasons.CashOut, $"Cierre de {percent} %", $"bet:{bet.Id}:cashout:{bet.Version}");
            if (percent == 100)
            {
                await NotifyClosedAsync(bet);
            }

            return ServiceResult<Bet>.Ok(bet);
        }

        private async Task<CashOutQuoteDto> ValueAsync(Bet bet)
        {
            var quote = new CashOutQuoteDto { Stake = (long)Math.Floor(bet.Stake * bet.ActiveShare), PotentialPayout = bet.PotentialPayout };
            quote.Reason = await WhyNotAsync(bet);
            if (quote.Reason != null)
            {
                return quote;
            }

            var probabilities = new Dictionary<int, decimal>();
            foreach (var leg in bet.Legs.Where(l => l.Status == LegStatus.Open))
            {
                probabilities[leg.SelectionId] = await ProbabilityAsync(leg);
            }

            var units = BetResolver.CashOutUnits(bet, probabilities) ?? 0m;
            var value = BetCalculator.Payout(bet.StakePerLine * bet.ActiveShare, units * (1 - _options.CashOutMargin / 100m));
            quote.Value = Math.Min(value, Math.Min(bet.MaxPayout, bet.PotentialPayout));
            quote.Available = quote.Value > 0;
            quote.Reason = quote.Available ? null : "Esa jugada ya no tiene valor de cierre.";
            return quote;
        }

        private async Task<string> WhyNotAsync(Bet bet)
        {
            if (bet.Status != BetStatus.Open)
            {
                return "Esa jugada ya está cerrada.";
            }

            if (bet.Kind == BetKind.Conditional || bet.Kind == BetKind.Reverse || bet.VoucherKind != null)
            {
                return "Este tipo de jugada no se puede cerrar antes.";
            }

            if (bet.GroupId != null && !await _context.GroupBettingRules.AnyAsync(r => r.GroupId == bet.GroupId && r.CashOutEnabled))
            {
                return "El grupo no permite cerrar jugadas antes de tiempo.";
            }

            var now = Now();
            var blocked = bet.Legs.Any(l => l.Status == LegStatus.Open
                && (l.SportEvent.Suspended
                    || l.Selection.Market.Status != MarketStatus.Open
                    || !l.Selection.Active
                    || (l.SportEvent.Status == EventStatus.Scheduled && l.SportEvent.StartsAt <= now)));
            return blocked ? "El cierre está suspendido por ahora. Vuelve a intentarlo en un momento." : null;
        }

        private async Task<decimal> ProbabilityAsync(BetLeg leg)
        {
            var profile = SportProfiles.Get(leg.SportEvent.Competition.Sport.Code);
            if (leg.Selection.Market.Type == MarketType.Builder)
            {
                var parts = BuilderCode.Parse(leg.Selection.Code);
                var selections = await _context.Selections.Include(s => s.Market).Where(s => parts.Contains(s.Id)).ToListAsync();
                return _builder.Price(leg.SportEvent, profile, selections.Select(s => (s.Market, s)).ToList()).Probability;
            }

            if (leg.Line == leg.Selection.Line)
            {
                return leg.Selection.Probability;
            }

            var grid = EventModel.Build(profile, PricingEngine.StateOf(leg.SportEvent));
            return 1m / grid.FairOdds((h, a) => MarketRules.Evaluate(leg.Selection.Market.Type, leg.Selection.Code, leg.Line, h, a));
        }

        private async Task GradeAsync(Bet bet)
        {
            foreach (var leg in bet.Legs)
            {
                var retired = leg.Selection.EntrantId == null
                    ? new List<EventEntrant>()
                    : await _context.EventEntrants.Where(e => e.SportEventId == leg.SportEventId && e.ScratchedAt != null).ToListAsync();
                _grader.Grade(bet, leg, retired);
            }
        }

        private async Task PayAsync(Bet bet, long amount, bool isCorrection)
        {
            if (amount == 0)
            {
                return;
            }

            var reason = isCorrection ? WalletReasons.BetCorrection
                : bet.Status == BetStatus.Void ? WalletReasons.BetRefund
                : WalletReasons.BetWon;
            await _wallets.SettleAsync(bet.Wallet, new WalletMovement
            {
                Amount = amount,
                Reason = reason,
                Description = isCorrection ? "Corrección del resultado" : BetMapper.KindName(bet),
                Reference = Reference(bet),
                Key = $"bet:{bet.Id}:settle:{bet.SettlementCount}"
            });
        }

        private Task<ServiceResult<WalletEntry>> PostAsync(Bet bet, long amount, string reason, string description, string key)
        {
            return _wallets.PostAsync(bet.Wallet, new WalletMovement
            {
                Amount = amount,
                Reason = reason,
                Description = description,
                Reference = Reference(bet),
                Key = key
            });
        }

        private async Task RefundAsync(Bet bet, string description)
        {
            bet.Status = BetStatus.Cancelled;
            bet.SettledAt = Now();
            bet.Version++;
            await RestoreVoucherAsync(bet);

            if (bet.VoucherKind != VoucherKind.FreeBet)
            {
                bet.SettledPayout = (long)Math.Round(bet.Stake * bet.ActiveShare, MidpointRounding.AwayFromZero);
                await PostAsync(bet, bet.SettledPayout, WalletReasons.BetRefund, description, $"bet:{bet.Id}:cancel");
            }

            await NotifyClosedAsync(bet);
        }

        private async Task RestoreVoucherAsync(Bet bet)
        {
            var voucher = await _context.Vouchers.FirstOrDefaultAsync(v => v.BetId == bet.Id);
            if (voucher != null)
            {
                voucher.UsedAt = null;
                voucher.BetId = null;
                voucher.Version++;
            }
        }

        private static Play ToPlay(BetDraft draft)
        {
            var bet = draft.Bet;
            var sports = draft.Legs.Select(l => l.Profile.Code).Distinct().ToList();
            var events = draft.Legs.Select(l => l.SportEvent).DistinctBy(e => e.Id).ToList();
            return new Play
            {
                ApplicationUserId = bet.ApplicationUserId,
                Product = PlayProduct.Bet,
                Reference = Reference(bet),
                Title = events.Count == 1 ? $"{BetMapper.KindName(bet)}: {events[0].Name}" : BetMapper.KindName(bet),
                Wallet = draft.Request.Wallet,
                ScopeId = draft.Request.ScopeId,
                GroupId = bet.GroupId,
                SportEventId = events.Count == 1 ? events[0].Id : null,
                SportCode = sports.Count == 1 ? sports[0] : null,
                Staked = draft.IsFree ? 0 : bet.Stake,
                Odds = bet.Odds,
                Legs = bet.Legs.Count,
                IsLive = bet.IsLive,
                IsVirtual = events.Any(e => e.Competition.IsVirtual)
            };
        }

        private static string Reference(Bet bet) => $"bet:{bet.Code}";

        private static PlayOutcome Outcome(Bet bet)
        {
            return bet.Status switch
            {
                BetStatus.Won => PlayOutcome.Won,
                BetStatus.Void => PlayOutcome.Void,
                BetStatus.CashedOut => PlayOutcome.CashedOut,
                BetStatus.Cancelled => PlayOutcome.Cancelled,
                BetStatus.Partial when bet.Payout > bet.Stake => PlayOutcome.Won,
                BetStatus.Partial when bet.Payout == bet.Stake => PlayOutcome.Void,
                _ => PlayOutcome.Lost
            };
        }

        private async Task NotifyClosedAsync(Bet bet)
        {
            await _plays.CloseAsync(bet.ApplicationUserId, Reference(bet), Outcome(bet), bet.Payout);
            foreach (var listener in _listeners)
            {
                await listener.ClosedAsync(bet);
            }
        }

        private async Task AnnounceAsync(Bet bet, long changed)
        {
            await _notifier.SendToUserAsync(bet.ApplicationUserId, "BetSettled", bet.ToDto());
            if (changed != 0)
            {
                await _notifier.WalletChangedAsync(bet.ApplicationUserId);
            }

            var message = bet.SettlementCount > 1 ? $"Se corrigió el resultado de tu jugada {bet.Code}. Pago final: {bet.Payout:N0} fichas."
                : bet.Status == BetStatus.Won ? $"Ganaste {bet.SettledPayout:N0} fichas con tu jugada {bet.Code}."
                : bet.Status == BetStatus.Void ? $"Tu jugada {bet.Code} quedó sin efecto y te devolvimos las fichas."
                : null;
            if (message != null)
            {
                await _notifications.NotifyAsync(bet.ApplicationUserId, new NotificationMessage(NotificationCategory.Bets, message, $"bets/{bet.Code}"));
            }
        }

        private Task<Bet> FindAsync(string userId, string code) =>
            Full().FirstOrDefaultAsync(b => b.Code == code && b.ApplicationUserId == userId);

        private IQueryable<Bet> Full()
        {
            return _context.Bets
                .WithDetails()
                .Include(b => b.Legs).ThenInclude(l => l.SportEvent).ThenInclude(e => e.Home)
                .Include(b => b.Legs).ThenInclude(l => l.SportEvent).ThenInclude(e => e.Away)
                .AsSplitQuery();
        }

        private static SlipQuoteDto ToQuote(BetDraft draft)
        {
            var bet = draft.Bet;
            return new SlipQuoteDto
            {
                Kind = bet.Kind,
                KindName = BetMapper.KindName(bet),
                Lines = bet.Lines,
                Stake = bet.StakePerLine,
                TotalStake = draft.IsFree ? 0 : bet.Stake,
                Odds = bet.Odds,
                WinChance = draft.WinChance,
                PotentialPayout = bet.PotentialPayout,
                MinStake = draft.MinStake,
                MaxStake = draft.MaxStake,
                Balance = draft.Balance,
                IsLive = bet.IsLive,
                CanPlace = draft.Problems.Count == 0 && draft.Request.Stake > 0,
                Problems = draft.Problems,
                Systems = SystemBets.ForLegs(draft.Legs.Count)
                    .Select(s => new SystemOptionDto { Name = s.Name, Folds = s.Folds.ToList(), Lines = s.Lines })
                    .ToList(),
                Legs = draft.Legs.Select((leg, index) => new SlipLegDto
                {
                    SelectionId = leg.Selection.Id,
                    EventId = leg.SportEvent.Id,
                    SportCode = leg.Profile.Code,
                    EventName = leg.SportEvent.Name,
                    StartsAt = leg.SportEvent.StartsAt,
                    EventStatus = leg.SportEvent.Status,
                    MarketName = leg.Market.Name,
                    SelectionName = leg.Selection.Name,
                    Line = bet.Legs.ElementAt(index).Line,
                    Odds = leg.Odds,
                    RequestedOdds = leg.Request.Odds,
                    IsBanker = leg.Request.IsBanker,
                    IsAvailable = leg.IsAvailable,
                    HomeStarter = leg.SportEvent.HomeStarter,
                    AwayStarter = leg.SportEvent.AwayStarter
                }).ToList()
            };
        }

        private DateTime Now() => _clock.GetUtcNow().UtcDateTime;
    }
}
