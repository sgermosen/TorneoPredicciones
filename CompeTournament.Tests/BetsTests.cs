using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using CompeTournament.Backend.Betting.Catalog;
using CompeTournament.Backend.Data;
using CompeTournament.Backend.Data.Entities;
using CompeTournament.Shared;
using CompeTournament.Shared.Betting;
using CompeTournament.Shared.Bets;
using CompeTournament.Shared.Sportsbook;
using CompeTournament.Shared.Wallets;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CompeTournament.Tests
{
    public class BetsTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;

        public BetsTests(ApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Single_bet_is_placed_once_and_paid_once()
        {
            var client = await _factory.ClientForAsync(TestApi.Player1);
            var id = await _factory.MatchAsync();
            var home = (await _factory.EventAsync(id)).Selection(MarketType.Winner, SelectionCodes.Home);
            var slip = BetSeed.Slip(200, home);

            var quote = await (await client.PostAsJsonAsync("/api/bets/quote", slip)).Content.ReadFromJsonAsync<SlipQuoteDto>();
            Assert.True(quote!.CanPlace);
            Assert.Equal((long)Math.Floor(200 * home.Odds), quote.PotentialPayout);
            Assert.Equal(home.Probability, quote.WinChance, 4);

            var before = await client.BalanceAsync();
            var bet = await client.PlaceAsync(slip);
            var retry = await client.PlaceAsync(slip);
            Assert.Equal(bet.Code, retry.Code);
            Assert.NotNull(bet.CanCancelUntil);
            Assert.Equal(before - 200, await client.BalanceAsync());

            await _factory.EventsAsync(e => e.FinishAsync(id, new EventResultRequest { HomeScore = 5, AwayScore = 2 }));
            await _factory.EventsAsync(e => e.FinishAsync(id, new EventResultRequest { HomeScore = 5, AwayScore = 2 }));

            bet = await client.BetAsync(bet.Code);
            Assert.Equal(BetStatus.Won, bet.Status);
            Assert.Equal(quote.PotentialPayout, bet.Payout);
            Assert.Equal(before - 200 + bet.Payout, await client.BalanceAsync());
            Assert.True(await _factory.LedgerMatchesAsync());
        }

        [Fact]
        public async Task Corrected_result_takes_the_prize_back()
        {
            var client = await _factory.ClientForAsync(TestApi.Player1);
            var id = await _factory.MatchAsync();
            var home = (await _factory.EventAsync(id)).Selection(MarketType.Winner, SelectionCodes.Home);
            var before = await client.BalanceAsync();
            var bet = await client.PlaceAsync(BetSeed.Slip(100, home));

            await _factory.EventsAsync(e => e.FinishAsync(id, new EventResultRequest { HomeScore = 4, AwayScore = 3 }));
            Assert.True(await client.BalanceAsync() > before);

            await _factory.EventsAsync(e => e.FinishAsync(id, new EventResultRequest { HomeScore = 3, AwayScore = 4 }));
            bet = await client.BetAsync(bet.Code);
            Assert.Equal(BetStatus.Lost, bet.Status);
            Assert.Equal(before - 100, await client.BalanceAsync());

            await _factory.EventsAsync(e => e.VoidMarketAsync(home.MarketId, "wrong_data"));
            Assert.Equal(BetStatus.Void, (await client.BetAsync(bet.Code)).Status);
            Assert.Equal(before, await client.BalanceAsync());
            Assert.True(await _factory.LedgerMatchesAsync());
        }

        [Fact]
        public async Task Bet_confirmed_while_its_event_was_settling_is_paid_on_the_next_round()
        {
            var client = await _factory.ClientForAsync(await _factory.CreatePlayerAsync());
            var id = await _factory.MatchAsync();
            var home = (await _factory.EventAsync(id)).Selection(MarketType.Winner, SelectionCodes.Home);
            var bet = await client.PlaceAsync(BetSeed.Slip(100, home));
            await SetStatusAsync(bet.Code, BetStatus.Cancelled);
            await _factory.EventsAsync(e => e.FinishAsync(id, new EventResultRequest { HomeScore = 5, AwayScore = 2 }));
            await SetStatusAsync(bet.Code, BetStatus.Open);

            await _factory.EventsAsync(e => e.SettlePendingAsync());

            Assert.Equal(BetStatus.Won, (await client.BetAsync(bet.Code)).Status);
            Assert.True(await _factory.LedgerMatchesAsync());
        }

        [Fact]
        public async Task Correction_never_leaves_a_negative_balance()
        {
            var client = await _factory.ClientForAsync("organizador@example.com");
            var id = await _factory.MatchAsync();
            var home = (await _factory.EventAsync(id)).Selection(MarketType.Winner, SelectionCodes.Home);
            await client.PlaceAsync(BetSeed.Slip(await client.BalanceAsync(), home));
            await _factory.EventsAsync(e => e.FinishAsync(id, new EventResultRequest { HomeScore = 4, AwayScore = 3 }));

            var other = (await _factory.EventAsync(await _factory.MatchAsync())).Selection(MarketType.Winner, SelectionCodes.Home);
            await client.PlaceAsync(BetSeed.Slip(await client.BalanceAsync() - 5, other));
            await _factory.EventsAsync(e => e.FinishAsync(id, new EventResultRequest { HomeScore = 3, AwayScore = 4 }));

            Assert.Equal(0, await client.BalanceAsync());
            Assert.True(await _factory.LedgerMatchesAsync());
        }

        [Fact]
        public async Task Combo_needs_every_leg_and_different_events()
        {
            var client = await _factory.ClientForAsync(TestApi.Player1);
            var first = await _factory.EventAsync(await _factory.MatchAsync());
            var second = await _factory.EventAsync(await _factory.MatchAsync(SportProfiles.Basketball));
            var home = first.Selection(MarketType.Winner, SelectionCodes.Home);

            Assert.Contains("Crear jugada", await client.RejectedAsync(BetSeed.Slip(50, home, first.Selection(MarketType.Total, SelectionCodes.Over))));

            var bet = await client.PlaceAsync(BetSeed.Slip(50, home, second.Selection(MarketType.Winner, SelectionCodes.Away)));
            Assert.Equal("Combinada de 2", bet.KindName);
            await _factory.EventsAsync(e => e.FinishAsync(first.Id, new EventResultRequest { HomeScore = 6, AwayScore = 1 }));
            Assert.Equal(BetStatus.Open, (await client.BetAsync(bet.Code)).Status);
            await _factory.EventsAsync(e => e.VoidAsync(second.Id, "postponed"));

            bet = await client.BetAsync(bet.Code);
            Assert.Equal(BetStatus.Won, bet.Status);
            Assert.Equal((long)Math.Floor(50 * home.Odds), bet.Payout);
        }

        [Fact]
        public async Task System_with_banker_counts_its_lines()
        {
            var client = await _factory.ClientForAsync(TestApi.Player1);
            var events = new List<SportEvent>();
            for (var i = 0; i < 4; i++)
            {
                events.Add(await _factory.EventAsync(await _factory.MatchAsync()));
            }

            var slip = BetSeed.Slip(10, events.Select(e => e.Selection(MarketType.Winner, SelectionCodes.Home)).ToArray());
            slip.Kind = BetKind.System;
            slip.Folds = new List<int> { 3 };
            slip.Legs[0].IsBanker = true;
            var before = await client.BalanceAsync();
            var bet = await client.PlaceAsync(slip);
            Assert.Equal(3, bet.Lines);
            Assert.Equal(30, bet.Stake);
            Assert.Equal(before - 30, await client.BalanceAsync());

            for (var i = 0; i < 4; i++)
            {
                var home = i == 3 ? 1 : 5;
                await _factory.EventsAsync(e => e.FinishAsync(events[i].Id, new EventResultRequest { HomeScore = home, AwayScore = 2 }));
            }

            var expected = (long)Math.Floor(10 * slip.Legs.Take(3).Aggregate(1m, (product, leg) => product * leg.Odds));
            Assert.Equal(expected, (await client.BetAsync(bet.Code)).Payout);
        }

        [Fact]
        public async Task Teaser_uses_the_moved_line()
        {
            var client = await _factory.ClientForAsync(TestApi.Player1);
            var first = await _factory.EventAsync(await _factory.MatchAsync(SportProfiles.Basketball));
            var second = await _factory.EventAsync(await _factory.MatchAsync(SportProfiles.Basketball));
            var over = first.Selection(MarketType.Total, SelectionCodes.Over);
            var under = second.Selection(MarketType.Total, SelectionCodes.Under);
            var slip = BetSeed.Slip(100, over, under);
            slip.Kind = BetKind.Teaser;
            slip.TeaserPoints = 4;

            var bet = await client.PlaceAsync(slip);
            Assert.Equal(over.Line - 4, bet.Legs[0].Line);
            Assert.Equal(under.Line + 4, bet.Legs[1].Line);

            var low = (int)Math.Floor(over.Line!.Value) - 2;
            var high = (int)Math.Ceiling(under.Line!.Value) + 2;
            await _factory.EventsAsync(e => e.FinishAsync(first.Id, new EventResultRequest { HomeScore = low - 100, AwayScore = 100 }));
            await _factory.EventsAsync(e => e.FinishAsync(second.Id, new EventResultRequest { HomeScore = high - 100, AwayScore = 100 }));
            Assert.Equal(183, (await client.BetAsync(bet.Code)).Payout);

            slip = BetSeed.Slip(100, (await _factory.EventAsync(await _factory.MatchAsync())).Selection(MarketType.Winner, SelectionCodes.Home), over);
            slip.Kind = BetKind.Teaser;
            slip.TeaserPoints = 4;
            await client.RejectedAsync(slip);
        }

        [Fact]
        public async Task Moved_price_asks_before_betting()
        {
            var client = await _factory.ClientForAsync(TestApi.Player1);
            var home = (await _factory.EventAsync(await _factory.MatchAsync())).Selection(MarketType.Winner, SelectionCodes.Home);
            var slip = BetSeed.Slip(50, home);
            await _factory.EventsAsync(e => e.SetOddsAsync(home.Id, home.Odds - 0.1m));

            var response = await client.PostAsJsonAsync("/api/bets", slip);
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
            Assert.Contains("quote", await response.Content.ReadAsStringAsync());

            slip.OddsPolicy = OddsPolicy.Any;
            Assert.Equal(home.Odds - 0.1m, (await client.PlaceAsync(slip)).Odds);
        }

        [Fact]
        public async Task Bet_can_be_cancelled_while_the_price_holds()
        {
            var client = await _factory.ClientForAsync(TestApi.Player1);
            var home = (await _factory.EventAsync(await _factory.MatchAsync())).Selection(MarketType.Winner, SelectionCodes.Home);
            var before = await client.BalanceAsync();
            var bet = await client.PlaceAsync(BetSeed.Slip(75, home));
            Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync($"/api/bets/{bet.Code}")).StatusCode);
            Assert.Equal(before, await client.BalanceAsync());
            Assert.Equal(HttpStatusCode.Conflict, (await client.DeleteAsync($"/api/bets/{bet.Code}")).StatusCode);

            bet = await client.PlaceAsync(BetSeed.Slip(75, home));
            await _factory.EventsAsync(e => e.SetOddsAsync(home.Id, home.Odds + 0.3m));
            Assert.Equal(HttpStatusCode.Conflict, (await client.DeleteAsync($"/api/bets/{bet.Code}")).StatusCode);
        }

        [Fact]
        public async Task Cash_out_pays_part_and_keeps_the_rest_alive()
        {
            var client = await _factory.ClientForAsync(TestApi.Player1);
            var id = await _factory.MatchAsync(SportProfiles.Basketball);
            var home = (await _factory.EventAsync(id)).Selection(MarketType.Winner, SelectionCodes.Home);
            var bet = await client.PlaceAsync(BetSeed.Slip(1000, home));
            var opening = await client.GetAsync<CashOutQuoteDto>($"/api/bets/{bet.Code}/cashout");
            Assert.InRange(opening.Value, 850, 999);

            await _factory.EventsAsync(e => e.UpdateLiveAsync(id, new LiveScoreRequest { HomeScore = 60, AwayScore = 50, Progress = 0.5 }));
            var live = await client.GetAsync<CashOutQuoteDto>($"/api/bets/{bet.Code}/cashout");
            Assert.True(live.Available);
            Assert.InRange(live.Value, 1300, bet.PotentialPayout);

            var stale = await client.PostAsJsonAsync($"/api/bets/{bet.Code}/cashout", new CashOutRequest { Percent = 40, ExpectedValue = live.Value + 50 });
            Assert.Equal(HttpStatusCode.Conflict, stale.StatusCode);

            var before = await client.BalanceAsync();
            var closed = await client.PostAsJsonAsync($"/api/bets/{bet.Code}/cashout", new CashOutRequest { Percent = 40, ExpectedValue = live.Value });
            var partial = await closed.Content.ReadFromJsonAsync<BetDto>();
            Assert.Equal((long)Math.Floor(live.Value * 0.4m), partial!.CashedOut);
            Assert.Equal(0.6m, partial.ActiveShare);
            Assert.Equal(BetStatus.Open, partial.Status);
            Assert.Equal(before + partial.CashedOut, await client.BalanceAsync());

            await _factory.EventsAsync(e => e.SuspendAsync(id, null, true, null));
            Assert.False((await client.GetAsync<CashOutQuoteDto>($"/api/bets/{bet.Code}/cashout")).Available);

            await _factory.EventsAsync(e => e.FinishAsync(id, new EventResultRequest { HomeScore = 100, AwayScore = 90 }));
            bet = await client.BetAsync(bet.Code);
            Assert.Equal(partial.CashedOut + (long)Math.Floor(600 * home.Odds), bet.Payout);
            Assert.True(await _factory.LedgerMatchesAsync());
        }

        [Fact]
        public async Task Auto_cash_out_closes_at_the_target()
        {
            var client = await _factory.ClientForAsync(TestApi.Player1);
            var id = await _factory.MatchAsync(SportProfiles.Basketball);
            var bet = await client.PlaceAsync(BetSeed.Slip(500, (await _factory.EventAsync(id)).Selection(MarketType.Winner, SelectionCodes.Home)));
            Assert.Equal(HttpStatusCode.NoContent, (await client.PutAsJsonAsync($"/api/bets/{bet.Code}/auto-cashout", new AutoCashOutRequest { Value = 650 })).StatusCode);

            await _factory.EventsAsync(e => e.UpdateLiveAsync(id, new LiveScoreRequest { HomeScore = 20, AwayScore = 21, Progress = 0.2 }));
            Assert.Equal(BetStatus.Open, (await client.BetAsync(bet.Code)).Status);

            await _factory.EventsAsync(e => e.UpdateLiveAsync(id, new LiveScoreRequest { HomeScore = 70, AwayScore = 56, Progress = 0.6 }));
            bet = await client.BetAsync(bet.Code);
            Assert.Equal(BetStatus.CashedOut, bet.Status);
            Assert.True(bet.Payout >= 650);
        }

        [Fact]
        public async Task Big_lead_pays_before_the_end()
        {
            var client = await _factory.ClientForAsync(TestApi.Player1);
            var id = await _factory.MatchAsync(SportProfiles.Soccer);
            var bet = await client.PlaceAsync(BetSeed.Slip(100, (await _factory.EventAsync(id)).Selection(MarketType.MatchResult, SelectionCodes.Home)));
            await _factory.EventsAsync(e => e.UpdateLiveAsync(id, new LiveScoreRequest { HomeScore = 2, AwayScore = 0, Progress = 0.3 }));
            Assert.Equal(BetStatus.Won, (await client.BetAsync(bet.Code)).Status);

            await _factory.EventsAsync(e => e.FinishAsync(id, new EventResultRequest { HomeScore = 2, AwayScore = 3 }));
            bet = await client.BetAsync(bet.Code);
            Assert.Equal(BetStatus.Won, bet.Status);
            Assert.Contains("ventaja", bet.Legs[0].Note);
        }

        [Fact]
        public async Task Late_bets_and_changed_starters_are_returned()
        {
            var client = await _factory.ClientForAsync(TestApi.Player1);
            var id = await _factory.MatchAsync();
            await _factory.InScopeAsync(services => services.GetRequiredService<ApplicationDbContext>().SportEvents
                .Where(e => e.Id == id)
                .ExecuteUpdateAsync(e => e.SetProperty(x => x.HomeStarter, "Pérez").SetProperty(x => x.AwayStarter, "Gómez")));
            var home = (await _factory.EventAsync(id)).Selection(MarketType.Winner, SelectionCodes.Home);
            var listed = BetSeed.Slip(60, home);
            listed.Legs[0].OnlyListedStarters = true;
            var withStarter = await client.PlaceAsync(listed);
            var action = await client.PlaceAsync(BetSeed.Slip(60, home));

            await _factory.InScopeAsync(services => services.GetRequiredService<ApplicationDbContext>().SportEvents
                .Where(e => e.Id == id)
                .ExecuteUpdateAsync(e => e.SetProperty(x => x.AwayStarter, "Suplente")));
            await _factory.EventsAsync(e => e.FinishAsync(id, new EventResultRequest { HomeScore = 5, AwayScore = 1 }));
            Assert.Equal(BetStatus.Void, (await client.BetAsync(withStarter.Code)).Status);
            Assert.Equal(BetStatus.Won, (await client.BetAsync(action.Code)).Status);

            id = await _factory.MatchAsync();
            var late = await client.PlaceAsync(BetSeed.Slip(60, (await _factory.EventAsync(id)).Selection(MarketType.Winner, SelectionCodes.Home)));
            await _factory.EventsAsync(e => e.UpdateLiveAsync(id, new LiveScoreRequest { HomeScore = 1, AwayScore = 0, Progress = 0.1, StartedAt = DateTime.UtcNow.AddMinutes(-20) }));
            await _factory.EventsAsync(e => e.FinishAsync(id, new EventResultRequest { HomeScore = 5, AwayScore = 1 }));
            Assert.Equal(BetStatus.Void, (await client.BetAsync(late.Code)).Status);
        }

        [Fact]
        public async Task Scratched_favourite_reduces_the_winning_price()
        {
            var client = await _factory.ClientForAsync(TestApi.Player1);
            var race = await _factory.EventAsync(await _factory.RaceAsync());
            var third = race.Selection(MarketType.RaceWinner, "E3");
            var bet = await client.PlaceAsync(BetSeed.Slip(100, third));
            var scratched = await client.PlaceAsync(BetSeed.Slip(100, race.Selection(MarketType.RaceWinner, "E1")));
            await _factory.EventsAsync(e => e.ScratchAsync(race.Id, race.Entrants.Single(r => r.Number == 1).Id));
            race = await _factory.EventAsync(race.Id);
            await _factory.EventsAsync(e => e.FinishAsync(race.Id, race.Order(3, 2, 4)));

            var deduction = race.Entrants.Single(r => r.Number == 1).Deduction;
            Assert.True(deduction > 0);
            bet = await client.BetAsync(bet.Code);
            Assert.Equal((long)Math.Floor(100 * (1 + (third.Odds - 1) * (100 - deduction) / 100m)), bet.Payout);
            Assert.Equal(BetStatus.Void, (await client.BetAsync(scratched.Code)).Status);
        }

        [Fact]
        public async Task Same_game_bet_is_priced_together()
        {
            var client = await _factory.ClientForAsync(TestApi.Player1);
            var sportEvent = await _factory.EventAsync(await _factory.MatchAsync(SportProfiles.Soccer));
            var home = sportEvent.Selection(MarketType.MatchResult, SelectionCodes.Home);
            var over = sportEvent.Selection(MarketType.Total, SelectionCodes.Over, line: 2.5m);
            var url = $"/api/sportsbook/events/{sportEvent.Id}/builder";

            var built = await (await client.PostAsJsonAsync(url, new BuilderRequest { SelectionIds = { home.Id, over.Id } })).Content.ReadFromJsonAsync<BuilderQuoteDto>();
            Assert.True(built!.Odds < built.MultipliedOdds);
            Assert.True(built.WinChance > home.Probability * over.Probability);

            var impossible = await client.PostAsJsonAsync(url, new BuilderRequest { SelectionIds = { home.Id, sportEvent.Selection(MarketType.MatchResult, SelectionCodes.Away).Id } });
            Assert.Equal(HttpStatusCode.BadRequest, impossible.StatusCode);
            var redundant = await client.PostAsJsonAsync(url, new BuilderRequest { SelectionIds = { home.Id, sportEvent.Selection(MarketType.DoubleChance, SelectionCodes.HomeOrDraw).Id } });
            Assert.Contains("incluida", await redundant.Content.ReadAsStringAsync());

            var bet = await client.PlaceAsync(BetSeed.Slip(100, new Selection { Id = built.SelectionId, Odds = built.Odds }));
            Assert.InRange((await client.GetAsync<CashOutQuoteDto>($"/api/bets/{bet.Code}/cashout")).Value, 80, 99);
            await _factory.EventsAsync(e => e.FinishAsync(sportEvent.Id, new EventResultRequest { HomeScore = 3, AwayScore = 1 }));
            Assert.Equal((long)Math.Floor(100 * built.Odds), (await client.BetAsync(bet.Code)).Payout);
        }

        [Fact]
        public async Task Group_bets_use_group_chips_and_stay_hidden_until_the_start()
        {
            var groupId = await GroupAsync();
            var player = await _factory.ClientForAsync(TestApi.Player1);
            var friend = await _factory.ClientForAsync(TestApi.Player2);
            var id = await _factory.MatchAsync(SportProfiles.Basketball, groupId);
            var home = (await _factory.EventAsync(id)).Selection(MarketType.Winner, SelectionCodes.Home);

            Assert.Contains("fichas de su grupo", await player.RejectedAsync(BetSeed.Slip(20, home)));
            var slip = BetSeed.Slip(20, home);
            slip.Wallet = WalletKind.Group;
            slip.ScopeId = groupId;
            slip.IsShared = true;
            var before = await player.BalanceAsync(WalletKind.Group, groupId);
            var bet = await player.PlaceAsync(slip);
            Assert.Equal(before - 20, await player.BalanceAsync(WalletKind.Group, groupId));

            Assert.Equal(HttpStatusCode.NotFound, (await friend.GetAsync($"/api/bets/{bet.Code}")).StatusCode);
            await _factory.EventsAsync(e => e.UpdateLiveAsync(id, new LiveScoreRequest { HomeScore = 2, AwayScore = 0, Progress = 0.01 }));
            Assert.Equal(bet.Code, (await friend.BetAsync(bet.Code)).Code);

            var copy = await friend.GetAsync<SlipRequest>($"/api/bets/{bet.Code}/slip");
            Assert.Equal(bet.Code, copy.CopiedFrom);
            copy.RequestId = Guid.NewGuid().ToString("N");
            Assert.Equal(bet.Code, (await friend.PlaceAsync(copy)).CopiedFrom);
        }

        [Fact]
        public async Task Dominican_parlay_rule_moves_even_lines_to_130()
        {
            var groupId = await GroupAsync();
            await _factory.InScopeAsync(services => services.GetRequiredService<ApplicationDbContext>().GroupBettingRules
                .Where(r => r.GroupId == groupId)
                .ExecuteUpdateAsync(r => r.SetProperty(x => x.DominicanParlay, true)));
            var client = await _factory.ClientForAsync(TestApi.Player1);
            var selections = new List<Selection>();
            for (var i = 0; i < 2; i++)
            {
                var home = (await _factory.EventAsync(await _factory.MatchAsync())).Selection(MarketType.Winner, SelectionCodes.Home);
                await _factory.EventsAsync(e => e.SetOddsAsync(home.Id, OddsConverter.FromAmerican(-110)));
                home.Odds = OddsConverter.FromAmerican(-110);
                selections.Add(home);
            }

            var slip = BetSeed.Slip(100, selections.ToArray());
            slip.Wallet = WalletKind.Group;
            slip.ScopeId = groupId;
            var quote = await (await client.PostAsJsonAsync("/api/bets/quote", slip)).Content.ReadFromJsonAsync<SlipQuoteDto>();
            Assert.Equal(3.130178m, quote!.Odds, 4);
        }

        [Fact]
        public async Task Free_bet_returns_only_the_profit()
        {
            var client = await _factory.ClientForAsync(TestApi.Player2);
            var userId = await _factory.UserIdAsync(TestApi.Player2);
            var voucherId = await _factory.InScopeAsync(async services =>
            {
                var context = services.GetRequiredService<ApplicationDbContext>();
                var voucher = new Voucher { ApplicationUserId = userId, Kind = VoucherKind.FreeBet, Name = "Jugada gratis", Value = 100, CreatedAt = DateTime.UtcNow, ExpiresAt = DateTime.UtcNow.AddDays(1) };
                context.Vouchers.Add(voucher);
                await context.SaveChangesAsync();
                return voucher.Id;
            });

            var id = await _factory.MatchAsync();
            var home = (await _factory.EventAsync(id)).Selection(MarketType.Winner, SelectionCodes.Home);
            var before = await client.BalanceAsync();
            var slip = BetSeed.Slip(1, home);
            slip.VoucherId = voucherId;
            var bet = await client.PlaceAsync(slip);
            Assert.Equal(before, await client.BalanceAsync());
            Assert.Empty(await client.GetAsync<VoucherDto[]>("/api/bets/vouchers"));

            await _factory.EventsAsync(e => e.FinishAsync(id, new EventResultRequest { HomeScore = 5, AwayScore = 1 }));
            Assert.Equal((long)Math.Floor(100 * home.Odds) - 100, (await client.BetAsync(bet.Code)).Payout);
        }

        [Fact]
        public async Task Limits_points_and_closed_events_are_rejected()
        {
            var client = await _factory.ClientForAsync(TestApi.Player1);
            var home = (await _factory.EventAsync(await _factory.MatchAsync())).Selection(MarketType.Winner, SelectionCodes.Home);
            Assert.Contains("mínima", await client.RejectedAsync(BetSeed.Slip(5, home)));
            Assert.Contains("máximo", await client.RejectedAsync(BetSeed.Slip(60000, home)));

            var points = BetSeed.Slip(50, home);
            points.Wallet = WalletKind.Points;
            Assert.Contains("puntos no se apuestan", await client.RejectedAsync(points));

            var started = (await _factory.EventAsync(await _factory.MatchAsync(startsInHours: -0.1))).Selection(MarketType.Winner, SelectionCodes.Home);
            Assert.Contains("ya cerr", await client.RejectedAsync(BetSeed.Slip(50, started)));
        }

        [Fact]
        public async Task Simultaneous_bets_cannot_overspend()
        {
            var groupId = await GroupAsync();
            var client = await _factory.ClientForAsync(TestApi.Player2);
            var balance = await client.BalanceAsync(WalletKind.Group, groupId);
            var home = (await _factory.EventAsync(await _factory.MatchAsync(groupId: groupId))).Selection(MarketType.Winner, SelectionCodes.Home);
            var stake = balance / 3;

            var responses = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ =>
            {
                var slip = BetSeed.Slip(stake, home);
                slip.Wallet = WalletKind.Group;
                slip.ScopeId = groupId;
                return client.PostAsJsonAsync("/api/bets", slip);
            }));

            Assert.Equal(3, responses.Count(r => r.IsSuccessStatusCode));
            Assert.Equal(balance - 3 * stake, await client.BalanceAsync(WalletKind.Group, groupId));
            Assert.True(await _factory.LedgerMatchesAsync());
        }

        [Fact]
        public async Task My_bets_are_split_between_open_and_settled()
        {
            var client = await _factory.ClientForAsync(TestApi.Player1);
            var id = await _factory.MatchAsync();
            var bet = await client.PlaceAsync(BetSeed.Slip(40, (await _factory.EventAsync(id)).Selection(MarketType.Winner, SelectionCodes.Away)));
            var open = await client.GetAsync<PagedResult<BetDto>>("/api/bets?open=true&pageSize=50");
            Assert.Contains(open.Items, b => b.Code == bet.Code);
            Assert.All(open.Items, b => Assert.Equal(BetStatus.Open, b.Status));

            await _factory.EventsAsync(e => e.FinishAsync(id, new EventResultRequest { HomeScore = 5, AwayScore = 1 }));
            var settled = await client.GetAsync<PagedResult<BetDto>>("/api/bets?open=false&pageSize=50");
            Assert.Equal(BetStatus.Lost, settled.Items.Single(b => b.Code == bet.Code).Status);
        }

        private Task<int> GroupAsync()
        {
            return _factory.InScopeAsync(async services =>
            {
                var context = services.GetRequiredService<ApplicationDbContext>();
                var group = await context.Groups.SingleAsync(g => g.InviteCode == "FICHAS2026");
                if (!await context.GroupBettingRules.AnyAsync(r => r.GroupId == group.Id))
                {
                    context.GroupBettingRules.Add(new GroupBettingRules { GroupId = group.Id, Enabled = true, UpdatedAt = DateTime.UtcNow });
                }

                foreach (var email in new[] { TestApi.Player1, TestApi.Player2 })
                {
                    var user = await context.Users.SingleAsync(u => u.Email == email);
                    var member = await context.GroupUsers.FirstOrDefaultAsync(gu => gu.GroupId == group.Id && gu.ApplicationUserId == user.Id);
                    if (member == null)
                    {
                        context.GroupUsers.Add(new GroupUser { GroupId = group.Id, ApplicationUserId = user.Id, IsAccepted = true });
                    }
                }

                await context.SaveChangesAsync();
                var credits = services.GetRequiredService<Backend.Wallets.IGroupCreditsService>();
                foreach (var email in new[] { TestApi.Player1, TestApi.Player2 })
                {
                    await credits.PostAsync(group.Id, (await context.Users.SingleAsync(u => u.Email == email)).Id, new Backend.Wallets.WalletMovement
                    {
                        Amount = 300,
                        Reason = Backend.Wallets.WalletReasons.AdminAdjustment
                    });
                }

                return group.Id;
            });
        }

        private Task SetStatusAsync(string code, BetStatus status) =>
            _factory.InScopeAsync(services => services.GetRequiredService<ApplicationDbContext>().Bets
                .Where(b => b.Code == code)
                .ExecuteUpdateAsync(b => b.SetProperty(x => x.Status, status)));
    }
}
