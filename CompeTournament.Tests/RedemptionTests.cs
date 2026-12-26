using System.Threading.Tasks;
using CompeTournament.Mobile.Core.Services;
using CompeTournament.Shared.Auth;
using CompeTournament.Shared.Tournaments;
using Xunit;

namespace CompeTournament.Tests
{
    public class RedemptionTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;

        public RedemptionTests(ApiFactory factory)
        {
            _factory = factory;
        }

        private async Task<ApiClient> ClientAsync(string email, string password)
        {
            var store = new InMemoryTokenStore();
            var client = new ApiClient(_factory.CreateClient(), store);
            var token = await client.LoginAsync(new TokenRequest { Username = email, Password = password });
            await store.SetTokensAsync(token.Token, token.RefreshToken);
            return client;
        }

        private async Task GivePointsAsync(ApiClient owner, int groupId, string email, int amount)
        {
            var userId = await _factory.UserIdAsync(email);
            await owner.AdjustPointsAsync(groupId, userId, new AdjustPointsRequest { Amount = amount, Reason = "Prueba" });
        }

        [Fact]
        public async Task Redeem_DebitsPoints_AndRecordsRequest()
        {
            var owner = await ClientAsync("jugador1@example.com", "Torneo2026");
            var group = await owner.CreateGroupAsync(new CreateGroupRequest { Name = "Peña Canje", TournamentTypeId = 1 });
            await GivePointsAsync(owner, group.Id, "jugador1@example.com", 100);
            var item = await owner.CreateRedemptionItemAsync(group.Id, new CreateRedemptionItemRequest { Name = "Camiseta", CostPoints = 60, Stock = 2 });

            var redemption = await owner.RedeemAsync(group.Id, new RedeemRequest { RedemptionItemId = item.Id, DeliveryInfo = "Calle 1" });
            Assert.Equal("Requested", redemption.Status);
            Assert.Equal(60, redemption.CostPoints);

            var detail = await owner.GetGroupAsync(group.Id);
            Assert.Equal(40, detail.MyPrizePoints);

            var items = await owner.GetRedemptionItemsAsync(group.Id);
            Assert.Equal(1, items[0].Stock);

            var mine = await owner.GetMyRedemptionsAsync(group.Id);
            Assert.Single(mine);
        }

        [Fact]
        public async Task Redeem_InsufficientPoints_Fails()
        {
            var owner = await ClientAsync("jugador1@example.com", "Torneo2026");
            var group = await owner.CreateGroupAsync(new CreateGroupRequest { Name = "Peña Pobre", TournamentTypeId = 1 });
            await GivePointsAsync(owner, group.Id, "jugador1@example.com", 10);
            var item = await owner.CreateRedemptionItemAsync(group.Id, new CreateRedemptionItemRequest { Name = "Premio caro", CostPoints = 50 });

            await Assert.ThrowsAsync<ApiException>(() => owner.RedeemAsync(group.Id, new RedeemRequest { RedemptionItemId = item.Id }));
        }

        [Fact]
        public async Task Redeem_LeavesChipsAlone()
        {
            var owner = await ClientAsync("jugador1@example.com", "Torneo2026");
            var group = await owner.CreateGroupAsync(new CreateGroupRequest { Name = "Peña Mixta", TournamentTypeId = 1, CreditsEnabled = true, InitialCredits = 500 });
            var item = await owner.CreateRedemptionItemAsync(group.Id, new CreateRedemptionItemRequest { Name = "Trofeo", CostPoints = 10 });

            await Assert.ThrowsAsync<ApiException>(() => owner.RedeemAsync(group.Id, new RedeemRequest { RedemptionItemId = item.Id }));
            await GivePointsAsync(owner, group.Id, "jugador1@example.com", 12);
            await owner.RedeemAsync(group.Id, new RedeemRequest { RedemptionItemId = item.Id });

            var detail = await owner.GetGroupAsync(group.Id);
            Assert.Equal(2, detail.MyPrizePoints);
            Assert.Equal(500, detail.MyCredits);
        }

        [Fact]
        public async Task Reject_RefundsPoints_AndRestoresStock()
        {
            var owner = await ClientAsync("jugador1@example.com", "Torneo2026");
            var group = await owner.CreateGroupAsync(new CreateGroupRequest { Name = "Peña Reembolso", TournamentTypeId = 1 });
            await owner.InviteMemberAsync(group.Id, new InviteMemberRequest { Email = "jugador2@example.com" });
            await GivePointsAsync(owner, group.Id, "jugador2@example.com", 100);
            var item = await owner.CreateRedemptionItemAsync(group.Id, new CreateRedemptionItemRequest { Name = "Taza", CostPoints = 30, Stock = 1 });

            var redeemer = await ClientAsync("jugador2@example.com", "Torneo2026");
            var redemption = await redeemer.RedeemAsync(group.Id, new RedeemRequest { RedemptionItemId = item.Id });

            var afterRedeem = await redeemer.GetGroupAsync(group.Id);
            Assert.Equal(70, afterRedeem.MyPrizePoints);

            await owner.RejectRedemptionAsync(group.Id, redemption.Id);

            var afterRefund = await redeemer.GetGroupAsync(group.Id);
            Assert.Equal(100, afterRefund.MyPrizePoints);

            var items = await owner.GetRedemptionItemsAsync(group.Id);
            Assert.Equal(1, items[0].Stock);

            var all = await owner.GetGroupRedemptionsAsync(group.Id);
            Assert.Contains(all, r => r.Id == redemption.Id && r.Status == "Rejected");
        }

        [Fact]
        public async Task Deliver_MarksDelivered_WithoutRefund()
        {
            var owner = await ClientAsync("jugador1@example.com", "Torneo2026");
            var group = await owner.CreateGroupAsync(new CreateGroupRequest { Name = "Peña Entrega", TournamentTypeId = 1 });
            await GivePointsAsync(owner, group.Id, "jugador1@example.com", 80);
            var item = await owner.CreateRedemptionItemAsync(group.Id, new CreateRedemptionItemRequest { Name = "Código digital", CostPoints = 20, IsDigital = true });

            var redemption = await owner.RedeemAsync(group.Id, new RedeemRequest { RedemptionItemId = item.Id });
            await owner.DeliverRedemptionAsync(group.Id, redemption.Id, new DeliverRedemptionRequest { DeliveryReference = "ABC-123" });

            var mine = await owner.GetMyRedemptionsAsync(group.Id);
            Assert.Contains(mine, r => r.Id == redemption.Id && r.Status == "Delivered" && r.DeliveryReference == "ABC-123");

            var detail = await owner.GetGroupAsync(group.Id);
            Assert.Equal(60, detail.MyPrizePoints);
        }

        [Fact]
        public async Task Cancel_Own_RefundsPoints_AndRestoresStock()
        {
            var owner = await ClientAsync("jugador1@example.com", "Torneo2026");
            var group = await owner.CreateGroupAsync(new CreateGroupRequest { Name = "Peña Cancela", TournamentTypeId = 1 });
            await GivePointsAsync(owner, group.Id, "jugador1@example.com", 70);
            var item = await owner.CreateRedemptionItemAsync(group.Id, new CreateRedemptionItemRequest { Name = "Gorra", CostPoints = 25, Stock = 3 });

            var redemption = await owner.RedeemAsync(group.Id, new RedeemRequest { RedemptionItemId = item.Id });
            await owner.CancelRedemptionAsync(group.Id, redemption.Id);

            var detail = await owner.GetGroupAsync(group.Id);
            Assert.Equal(70, detail.MyPrizePoints);

            var items = await owner.GetRedemptionItemsAsync(group.Id);
            Assert.Equal(3, items[0].Stock);
        }

        [Fact]
        public async Task NonOwner_CannotCreateItem()
        {
            var owner = await ClientAsync("jugador1@example.com", "Torneo2026");
            var group = await owner.CreateGroupAsync(new CreateGroupRequest { Name = "Peña Privada", TournamentTypeId = 1 });
            await owner.InviteMemberAsync(group.Id, new InviteMemberRequest { Email = "jugador2@example.com" });

            var member = await ClientAsync("jugador2@example.com", "Torneo2026");
            await Assert.ThrowsAsync<ApiException>(() => member.CreateRedemptionItemAsync(group.Id, new CreateRedemptionItemRequest { Name = "Intruso", CostPoints = 10 }));
        }
    }
}
