namespace CompeTournament.Backend.Betting.Bets
{
    using CompeTournament.Backend.Betting.Catalog;
    using CompeTournament.Backend.Betting.Pricing;
    using CompeTournament.Backend.Betting.Settlement;
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Backend.Groups;
    using CompeTournament.Backend.Plays;
    using CompeTournament.Backend.Wallets;
    using CompeTournament.Shared.Betting;
    using CompeTournament.Shared.Bets;
    using CompeTournament.Shared.Plays;
    using CompeTournament.Shared.Sportsbook;
    using CompeTournament.Shared.Wallets;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Options;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class SlipBuilder : ISlipBuilder
    {
        private const decimal DominicanMin = 1.769230m;
        private const decimal DominicanMax = 1.999001m;

        private readonly ApplicationDbContext _context;
        private readonly IWalletService _wallets;
        private readonly IGroupAccessService _groups;
        private readonly BuilderPricer _builder;
        private readonly IEnumerable<IBetGuard> _guards;
        private readonly IPlayGate _gate;
        private readonly BettingOptions _options;
        private readonly TimeProvider _clock;

        public SlipBuilder(
            ApplicationDbContext context,
            IWalletService wallets,
            IGroupAccessService groups,
            BuilderPricer builder,
            IEnumerable<IBetGuard> guards,
            IPlayGate gate,
            IOptions<BettingOptions> options,
            TimeProvider clock)
        {
            _context = context;
            _wallets = wallets;
            _groups = groups;
            _builder = builder;
            _guards = guards;
            _gate = gate;
            _options = options.Value;
            _clock = clock;
        }

        public async Task<int> LiveDelayAsync(SlipRequest request)
        {
            var ids = request.Legs.Select(l => l.SelectionId).ToList();
            var isLive = await _context.Selections.AnyAsync(s => ids.Contains(s.Id) && s.Market.SportEvent.Status == EventStatus.Live);
            return isLive ? _options.LiveDelaySeconds : 0;
        }

        public async Task<BetDraft> BuildAsync(string userId, SlipRequest request)
        {
            var draft = new BetDraft { Request = request, UserId = userId, Now = _clock.GetUtcNow().UtcDateTime };
            await LoadLegsAsync(draft);
            await LoadWalletAsync(draft);

            foreach (var leg in draft.Legs)
            {
                CheckLeg(draft, leg);
            }

            var kind = request.Kind == BetKind.Combo && draft.Legs.Count == 1 ? BetKind.Single : request.Kind;
            var folds = CheckKind(draft, kind);
            draft.Bet = CreateBet(draft, kind, folds);
            await CheckVoucherAsync(draft);
            Price(draft);
            CheckStake(draft);

            foreach (var guard in _guards)
            {
                await guard.CheckAsync(draft);
            }

            var reason = await _gate.CheckAsync(new PlayRequest
            {
                UserId = userId,
                Product = PlayProduct.Bet,
                Wallet = request.Wallet,
                ScopeId = request.ScopeId,
                Stake = draft.IsFree ? 0 : draft.Bet.Stake,
                EventIds = draft.Legs.Select(l => l.SportEvent.Id).Distinct().ToList(),
                Sports = draft.Legs.Select(l => l.Profile.Code).Distinct().ToList()
            });
            if (reason != null)
            {
                draft.Reject(ProblemCodes.Limit, reason);
            }

            return draft;
        }

        private async Task LoadLegsAsync(BetDraft draft)
        {
            var ids = draft.Request.Legs.Select(l => l.SelectionId).ToList();
            var selections = await _context.Selections
                .Include(s => s.Market).ThenInclude(m => m.SportEvent).ThenInclude(e => e.Competition).ThenInclude(c => c.Sport)
                .Include(s => s.Market).ThenInclude(m => m.SportEvent).ThenInclude(e => e.Home)
                .Include(s => s.Market).ThenInclude(m => m.SportEvent).ThenInclude(e => e.Away)
                .Where(s => ids.Contains(s.Id))
                .AsSplitQuery()
                .ToDictionaryAsync(s => s.Id);

            foreach (var line in draft.Request.Legs)
            {
                if (!selections.TryGetValue(line.SelectionId, out var selection))
                {
                    draft.Reject(ProblemCodes.Unavailable, "Una de las jugadas ya no existe.", line.SelectionId);
                    continue;
                }

                var leg = new BetDraftLeg
                {
                    Request = line,
                    Selection = selection,
                    Profile = SportProfiles.Get(selection.Market.SportEvent.Competition.Sport.Code),
                    Odds = selection.Odds,
                    Line = selection.Line,
                    Probability = selection.Probability
                };
                draft.Legs.Add(leg);

                if (selection.Market.Type == MarketType.Builder)
                {
                    await PriceBuilderAsync(draft, leg);
                }
            }
        }

        private async Task PriceBuilderAsync(BetDraft draft, BetDraftLeg leg)
        {
            var parts = BuilderCode.Parse(leg.Selection.Code);
            var selections = await _context.Selections.Include(s => s.Market).Where(s => parts.Contains(s.Id)).ToListAsync();
            var price = _builder.Price(leg.SportEvent, leg.Profile, selections.Select(s => (s.Market, s)).ToList());
            if (price.Error != null || selections.Any(s => !s.Active || s.Market.Status != MarketStatus.Open))
            {
                draft.Reject(ProblemCodes.Unavailable, "La jugada combinada del partido ya no está disponible.", leg.Selection.Id);
                return;
            }

            leg.Odds = price.Odds;
            leg.Probability = price.Probability;
        }

        private async Task LoadWalletAsync(BetDraft draft)
        {
            var request = draft.Request;
            if (request.Wallet != WalletKind.Personal && request.Wallet != WalletKind.Group && request.Wallet != WalletKind.Contest)
            {
                draft.Reject(ProblemCodes.WrongWallet, "Los puntos no se apuestan: solo se usan fichas.");
                return;
            }

            if (request.Wallet == WalletKind.Personal)
            {
                request.ScopeId = 0;
            }

            if (request.Wallet == WalletKind.Group)
            {
                await LoadGroupAsync(draft);
            }

            draft.Balance = await _context.Wallets
                .Where(w => w.ApplicationUserId == draft.UserId && w.Kind == request.Wallet && w.ScopeId == request.ScopeId)
                .Select(w => (long?)w.Balance)
                .FirstOrDefaultAsync() ?? (request.Wallet == WalletKind.Personal ? await _wallets.GetBalanceAsync(draft.UserId, WalletKind.Personal) : 0);
        }

        private async Task LoadGroupAsync(BetDraft draft)
        {
            var isMember = await _groups.CanPlayAsync(draft.Request.ScopeId, draft.UserId);
            draft.Rules = isMember ? await _context.GroupBettingRules.AsNoTracking().FirstOrDefaultAsync(r => r.GroupId == draft.Request.ScopeId) : null;

            if (!isMember)
            {
                draft.Reject(ProblemCodes.WrongWallet, "Tu rol en ese grupo no permite jugar.");
            }
            else if (draft.Rules == null || !draft.Rules.Enabled)
            {
                draft.Reject(ProblemCodes.WrongWallet, "Este grupo no tiene las jugadas activadas.");
            }
        }

        private void CheckLeg(BetDraft draft, BetDraftLeg leg)
        {
            var sportEvent = leg.SportEvent;
            var id = leg.Selection.Id;
            var isLive = sportEvent.Status == EventStatus.Live;
            var isOpen = isLive || (sportEvent.Status == EventStatus.Scheduled && sportEvent.StartsAt > draft.Now);
            leg.IsAvailable = isOpen && !sportEvent.Suspended && leg.Market.Status == MarketStatus.Open && leg.Selection.Active && leg.Odds > 1m;

            if (!isOpen)
            {
                draft.Reject(ProblemCodes.Unavailable, $"{sportEvent.Name} ya cerró.", id);
            }
            else if (!leg.IsAvailable)
            {
                draft.Reject(ProblemCodes.Unavailable, $"{leg.Selection.Name} está suspendida por ahora.", id);
            }

            if (isLive && (leg.Market.Type == MarketType.Builder || draft.Rules?.LiveEnabled == false))
            {
                draft.Reject(ProblemCodes.Live, "Esa jugada no se acepta en vivo.", id);
            }

            if (sportEvent.GroupId != null && (draft.Request.Wallet != WalletKind.Group || draft.Request.ScopeId != sportEvent.GroupId))
            {
                draft.Reject(ProblemCodes.WrongWallet, $"{sportEvent.Name} se juega con las fichas de su grupo.", id);
            }

            if (sportEvent.GroupId == null && draft.Rules?.OfficialEvents == false)
            {
                draft.Reject(ProblemCodes.WrongWallet, "Este grupo solo juega sus propios eventos.", id);
            }

            if (draft.Request.Kind != BetKind.Teaser && leg.Request.Odds > 0 && HasMoved(leg, draft.Request.OddsPolicy))
            {
                draft.Reject(ProblemCodes.OddsChanged, $"La cuota de {leg.Selection.Name} cambió.", id);
            }

            if (draft.Rules?.DominicanParlay == true && draft.Request.Kind != BetKind.Single && draft.Legs.Count > 1
                && leg.Odds > DominicanMin && leg.Odds <= DominicanMax)
            {
                leg.Odds = OddsConverter.FromAmerican(-130);
            }
        }

        private static bool HasMoved(BetDraftLeg leg, OddsPolicy policy)
        {
            var difference = leg.Odds - leg.Request.Odds;
            return policy switch
            {
                OddsPolicy.Exact => Math.Abs(difference) > 0.0001m,
                OddsPolicy.Better => difference < -0.0001m,
                _ => false
            };
        }

        private List<int> CheckKind(BetDraft draft, BetKind kind)
        {
            var count = draft.Legs.Count;
            if (count > _options.MaxLegs)
            {
                draft.Reject(ProblemCodes.Kind, $"Puedes combinar hasta {_options.MaxLegs} jugadas.");
            }

            if (count > 1 && draft.Legs.GroupBy(l => l.SportEvent.Id).Any(g => g.Count() > 1))
            {
                draft.Reject(ProblemCodes.SameEvent, "Para unir jugadas del mismo partido usa \"Crear jugada\".");
            }

            switch (kind)
            {
                case BetKind.Single:
                    Require(draft, count == 1, "Una directa lleva una sola jugada.");
                    return new List<int> { 1 };
                case BetKind.Combo:
                    Require(draft, count >= 2, "Una combinada lleva dos jugadas o más.");
                    return new List<int> { Math.Max(1, count) };
                case BetKind.System:
                    return CheckSystem(draft);
                case BetKind.Teaser:
                    CheckTeaser(draft);
                    break;
                case BetKind.Conditional:
                    Require(draft, count >= 2 && count <= 5, "Una condicional lleva de dos a cinco jugadas.");
                    break;
                case BetKind.Reverse:
                    Require(draft, count >= 2 && count <= 4, "Una reversa lleva de dos a cuatro jugadas.");
                    break;
            }

            return new List<int> { Math.Max(1, count) };
        }

        private List<int> CheckSystem(BetDraft draft)
        {
            var count = draft.Legs.Count;
            var bankers = draft.Legs.Count(l => l.Request.IsBanker);
            var folds = draft.Request.Folds.Where(f => f >= 1 && f <= count && f > bankers).Distinct().OrderBy(f => f).ToList();
            Require(draft, count >= 3, "Un sistema lleva tres jugadas o más.");
            Require(draft, folds.Count > 0, "Elige de cuántas en cuántas se combinan las jugadas.");
            Require(draft, BetCalculator.CountLines(count, bankers, folds) <= _options.MaxLines, $"El sistema pasa de {_options.MaxLines} combinaciones.");
            return folds.Count > 0 ? folds : new List<int> { Math.Max(1, count) };
        }

        private static void CheckTeaser(BetDraft draft)
        {
            var count = draft.Legs.Count;
            Require(draft, count >= TeaserTable.MinLegs && count <= TeaserTable.MaxLegs, "Un teaser lleva de dos a seis jugadas.");
            if (draft.Legs.Count == 0)
            {
                return;
            }

            var sport = draft.Legs[0].Profile.Code;
            var points = TeaserTable.PointsFor(sport);
            var accepted = draft.Legs.All(l => l.Profile.Code == sport && TeaserTable.Accepts(sport, l.Market));
            Require(draft, accepted, "El teaser solo acepta hándicap y total de baloncesto o fútbol americano.");
            Require(draft, !accepted || points.Contains(draft.Request.TeaserPoints), $"Elige cuántos puntos mover: {string.Join(", ", points)}.");
        }

        private static void Require(BetDraft draft, bool condition, string message)
        {
            if (!condition)
            {
                draft.Reject(ProblemCodes.Kind, message);
            }
        }

        private static Bet CreateBet(BetDraft draft, BetKind kind, List<int> folds)
        {
            var isTeaser = kind == BetKind.Teaser;
            var legs = draft.Legs.Select((leg, index) => new BetLeg
            {
                Order = index + 1,
                SelectionId = leg.Selection.Id,
                Selection = leg.Selection,
                SportEventId = leg.SportEvent.Id,
                SportEvent = leg.SportEvent,
                Odds = leg.Odds,
                Line = isTeaser && leg.Line != null ? TeaserTable.Move(leg.Market.Type, leg.Selection.Code, leg.Line.Value, draft.Request.TeaserPoints) : leg.Line,
                IsBanker = kind == BetKind.System && leg.Request.IsBanker,
                IsLive = leg.SportEvent.Status == EventStatus.Live,
                Status = LegStatus.Open,
                Share = 1m,
                ListedStarters = leg.Request.OnlyListedStarters ? Starters(leg.SportEvent) : null,
                EventName = leg.SportEvent.Name,
                MarketName = leg.Market.Name,
                SelectionName = leg.Selection.Name
            }).ToList();

            return new Bet
            {
                ApplicationUserId = draft.UserId,
                RequestId = draft.Request.RequestId,
                GroupId = draft.Request.Wallet == WalletKind.Group ? draft.Request.ScopeId : null,
                ContestEntryId = draft.Request.Wallet == WalletKind.Contest ? draft.Request.ScopeId : null,
                Kind = kind,
                Folds = string.Join(",", folds),
                Lines = kind == BetKind.Reverse ? BetCalculator.ReverseChains(legs.Count)
                    : kind == BetKind.System ? BetCalculator.CountLines(legs.Count, legs.Count(l => l.IsBanker), folds)
                    : 1,
                TeaserPoints = isTeaser ? draft.Request.TeaserPoints : 0,
                ContinueOnTie = draft.Request.ContinueOnTie,
                IsLive = legs.Any(l => l.IsLive),
                IsShared = draft.Request.IsShared,
                Status = BetStatus.Open,
                ActiveShare = 1m,
                PlacedAt = draft.Now,
                Legs = legs
            };
        }

        private static string Starters(SportEvent sportEvent) => $"{sportEvent.HomeStarter}|{sportEvent.AwayStarter}";

        private async Task CheckVoucherAsync(BetDraft draft)
        {
            if (draft.Request.VoucherId == null)
            {
                return;
            }

            var voucher = await _context.Vouchers.FirstOrDefaultAsync(v => v.Id == draft.Request.VoucherId && v.ApplicationUserId == draft.UserId);
            if (voucher == null || voucher.UsedAt != null || voucher.ExpiresAt <= draft.Now)
            {
                draft.Reject(ProblemCodes.Voucher, "Ese beneficio ya se usó o venció.");
                return;
            }

            draft.Voucher = voucher;
            draft.Bet.VoucherKind = voucher.Kind;
            var single = draft.Bet.Kind == BetKind.Single || draft.Bet.Kind == BetKind.Combo;
            var odds = draft.Legs.Aggregate(1m, (product, leg) => product * leg.Odds);

            if (!single || draft.Request.Wallet != WalletKind.Personal)
            {
                draft.Reject(ProblemCodes.Voucher, "Los beneficios se usan en directas y combinadas con tus fichas personales.");
            }
            else if (draft.Legs.Count < Math.Max(1, voucher.MinLegs))
            {
                draft.Reject(ProblemCodes.Voucher, $"{voucher.Name} pide al menos {voucher.MinLegs} jugadas.");
            }
            else if (odds < voucher.MinOdds)
            {
                draft.Reject(ProblemCodes.Voucher, $"{voucher.Name} pide una cuota de {OddsConverter.Format(voucher.MinOdds, OddsFormat.American)} o mejor.");
            }

            switch (voucher.Kind)
            {
                case VoucherKind.FreeBet:
                    draft.Request.Stake = (long)voucher.Value;
                    break;
                case VoucherKind.Boost:
                    draft.Bet.BoostPercent = voucher.Value;
                    break;
                case VoucherKind.Insurance:
                    draft.Bet.VoucherValue = (long)voucher.Value;
                    break;
            }
        }

        private void Price(BetDraft draft)
        {
            var bet = draft.Bet;
            if (draft.Legs.Count == 0)
            {
                return;
            }

            var units = BetResolver.BestUnits(bet);
            bet.Odds = Math.Round(units / bet.Lines, 6);
            bet.MaxPayout = draft.Rules?.MaxPayout ?? _options.MaxPayout;
            bet.StakePerLine = draft.Request.Stake;
            bet.Stake = bet.StakePerLine * bet.Lines;
            bet.PotentialPayout = BestPayout(bet);
            draft.WinChance = Math.Round(WinChance(draft), 6);

            var maxStake = draft.Voucher != null && draft.Voucher.MaxStake > 0
                ? draft.Voucher.MaxStake
                : draft.Rules?.MaxStake ?? _options.MaxStake;
            draft.MinStake = draft.Rules?.MinStake ?? _options.MinStake;
            draft.MaxStake = Math.Max(0, Math.Min(maxStake / bet.Lines, (long)Math.Floor(bet.MaxPayout / Math.Max(units, 1m))));
        }

        private static long BestPayout(Bet bet)
        {
            var original = bet.Legs.Select(l => l.Status).ToList();
            var legs = bet.Legs.ToList();
            legs.ForEach(l => l.Status = LegStatus.Won);
            var payout = BetResolver.Resolve(bet).Payout;
            for (var i = 0; i < legs.Count; i++)
            {
                legs[i].Status = original[i];
            }

            return payout;
        }

        private static decimal WinChance(BetDraft draft)
        {
            var bankers = draft.Legs.Where(l => draft.Bet.Kind == BetKind.System && l.Request.IsBanker).ToList();
            var all = bankers.Aggregate(1m, (product, leg) => product * leg.Probability);
            var free = draft.Legs.Except(bankers).Select(l => l.Probability).ToList();
            var needed = Math.Max(0, BetResolver.ParseFolds(draft.Bet.Folds).Min() - bankers.Count);
            var exact = new decimal[free.Count + 1];
            exact[0] = 1m;
            for (var i = 0; i < free.Count; i++)
            {
                for (var wins = i + 1; wins >= 0; wins--)
                {
                    exact[wins] = exact[wins] * (1 - free[i]) + (wins > 0 ? exact[wins - 1] * free[i] : 0m);
                }
            }

            return all * exact.Skip(needed).Sum();
        }

        private static void CheckStake(BetDraft draft)
        {
            var stake = draft.Request.Stake;
            if (stake <= 0 || draft.Legs.Count == 0)
            {
                return;
            }

            if (stake < draft.MinStake && !draft.IsFree)
            {
                draft.Reject(ProblemCodes.Stake, $"La jugada mínima es de {draft.MinStake:N0} fichas.");
            }

            if (stake > draft.MaxStake)
            {
                draft.Reject(ProblemCodes.Stake, $"El máximo para esta jugada es de {draft.MaxStake:N0} fichas.");
            }

            if (!draft.IsFree && draft.Bet.Stake > draft.Balance)
            {
                draft.Reject(ProblemCodes.Balance, "No tienes suficientes fichas.");
            }
        }
    }
}
