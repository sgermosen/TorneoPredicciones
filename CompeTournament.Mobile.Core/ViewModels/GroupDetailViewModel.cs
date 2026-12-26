namespace CompeTournament.Mobile.Core.ViewModels
{
    using System.Collections.ObjectModel;
    using System.Linq;
    using System.Text;
    using CommunityToolkit.Mvvm.ComponentModel;
    using CommunityToolkit.Mvvm.Input;
    using CompeTournament.Mobile.Core.Services;
    using CompeTournament.Shared.Live;
    using CompeTournament.Shared.Tournaments;

    public partial class GroupDetailViewModel : BaseViewModel
    {
        private readonly IApiClient _apiClient;
        private readonly INavigationService _navigation;
        private readonly ILiveTournamentClient? _live;
        private readonly SynchronizationContext? _synchronizationContext;

        public GroupDetailViewModel(IApiClient apiClient, INavigationService navigation, ILiveTournamentClient? live = null)
        {
            _apiClient = apiClient;
            _navigation = navigation;
            _live = live;
            _synchronizationContext = SynchronizationContext.Current;
        }

        [ObservableProperty]
        private int _groupId;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Title))]
        [NotifyPropertyChangedFor(nameof(CanJoin))]
        [NotifyPropertyChangedFor(nameof(IsPending))]
        [NotifyPropertyChangedFor(nameof(CanManage))]
        [NotifyPropertyChangedFor(nameof(CanRedeem))]
        [NotifyPropertyChangedFor(nameof(CanSeeCredits))]
        [NotifyPropertyChangedFor(nameof(VisibilityText))]
        [NotifyPropertyChangedFor(nameof(PredictionCostText))]
        private GroupDetailDto? _group;

        [ObservableProperty]
        private string? _recap;

        [ObservableProperty]
        private string? _inviteCode;

        [ObservableProperty]
        private bool _isLive;

        public string Title => Group?.Name ?? "Grupo";

        public bool CanJoin => Group != null && !Group.IsMember;

        public bool IsPending => Group != null && Group.IsMember && !Group.IsAccepted;

        public bool CanManage => Group != null && Group.CanManage;

        public bool CanRedeem => Group != null && Group.IsAccepted;

        public bool CanSeeCredits => CanRedeem && Group!.CreditsEnabled;

        public string? VisibilityText => Group == null
            ? null
            : Group.IsPublic
                ? "Torneo público: cualquiera puede unirse."
                : "Torneo privado: solo por invitación.";

        public string? PredictionCostText => Group == null || !Group.CreditsEnabled
            ? null
            : Group.PredictionCost > 0
                ? $"Cada predicción cuesta {Group.PredictionCost} fichas."
                : "Predecir es gratis.";

        public ObservableCollection<MatchDto> Matches { get; } = new();

        public ObservableCollection<StandingDto> Standings { get; } = new();

        public ObservableCollection<LeaderboardEntryDto> Leaderboard { get; } = new();

        public async Task InitializeAsync(int groupId)
        {
            GroupId = groupId;
            await LoadAsync();
            await ConnectLiveAsync();
        }

        [RelayCommand]
        public async Task LoadAsync()
        {
            if (IsBusy)
            {
                return;
            }

            ClearError();

            try
            {
                IsBusy = true;

                var group = await _apiClient.GetGroupAsync(GroupId);
                Group = group;

                Replace(Matches, group.Matches);
                Replace(Standings, group.Standings);

                var leaderboard = await _apiClient.GetLeaderboardAsync(GroupId);
                Replace(Leaderboard, leaderboard);

                var recap = await _apiClient.GetRecapAsync(GroupId);
                Recap = recap.Text;

                if (group.IsMember)
                {
                    try
                    {
                        var invite = await _apiClient.GetInviteAsync(GroupId);
                        InviteCode = invite.Code;
                    }
                    catch (Exception)
                    {
                        InviteCode = null;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(DescribeError(ex));
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task ConnectLiveAsync()
        {
            if (_live == null)
            {
                return;
            }

            try
            {
                _live.MatchClosed += OnMatchClosed;
                await _live.JoinGroupAsync(GroupId);
                IsLive = true;
            }
            catch (Exception)
            {
                IsLive = false;
            }
        }

        private void OnMatchClosed(LiveMatchClosedDto payload)
        {
            if (payload.GroupId != GroupId)
            {
                return;
            }

            if (_synchronizationContext != null)
            {
                _synchronizationContext.Post(_ => _ = LoadAsync(), null);
            }
            else
            {
                _ = LoadAsync();
            }
        }

        [RelayCommand]
        private Task OpenMatchAsync(MatchDto match)
        {
            if (match == null)
            {
                return Task.CompletedTask;
            }

            return _navigation.GoToAsync(AppRoutes.MatchPrediction, new Dictionary<string, object>
            {
                ["matchId"] = match.Id
            });
        }

        [RelayCommand]
        private async Task JoinAsync()
        {
            if (Group == null || IsBusy)
            {
                return;
            }

            ClearError();

            try
            {
                IsBusy = true;
                await _apiClient.JoinGroupAsync(GroupId);
            }
            catch (Exception ex)
            {
                ShowError(DescribeError(ex));
                return;
            }
            finally
            {
                IsBusy = false;
            }

            await LoadAsync();
        }

        [RelayCommand]
        private Task OpenManageAsync()
        {
            if (Group == null)
            {
                return Task.CompletedTask;
            }

            return _navigation.GoToAsync(AppRoutes.GroupManage, new Dictionary<string, object>
            {
                ["groupId"] = GroupId
            });
        }

        [RelayCommand]
        private Task OpenRedeemAsync()
        {
            if (Group == null)
            {
                return Task.CompletedTask;
            }

            return _navigation.GoToAsync(AppRoutes.Redeem, new Dictionary<string, object>
            {
                ["groupId"] = GroupId
            });
        }

        [RelayCommand]
        private Task OpenCreditHistoryAsync()
        {
            if (Group == null)
            {
                return Task.CompletedTask;
            }

            return _navigation.GoToAsync(AppRoutes.CreditHistory, new Dictionary<string, object>
            {
                ["groupId"] = GroupId
            });
        }

        [RelayCommand]
        private Task OpenDuelsAsync()
        {
            if (Group == null)
            {
                return Task.CompletedTask;
            }

            return _navigation.GoToAsync(AppRoutes.Duels, new Dictionary<string, object>
            {
                ["groupId"] = GroupId
            });
        }

        public string BuildShareText()
        {
            var builder = new StringBuilder();
            builder.AppendLine($"{Group?.Name} - Copa Amistosa");

            if (Leaderboard.Count > 0)
            {
                builder.AppendLine();
                builder.AppendLine("Ranking:");
                var position = 1;
                foreach (var entry in Leaderboard.Take(3))
                {
                    builder.AppendLine($"{position}. {entry.FullName} - {entry.Points} pts");
                    position++;
                }
            }

            if (!string.IsNullOrWhiteSpace(Recap))
            {
                builder.AppendLine();
                builder.AppendLine(Recap);
            }

            if (!string.IsNullOrWhiteSpace(InviteCode))
            {
                builder.AppendLine();
                builder.AppendLine($"Únete con el código {InviteCode}");
                builder.AppendLine($"copaamistosa://join?code={InviteCode}");
            }

            return builder.ToString().TrimEnd();
        }

        private static void Replace<T>(ObservableCollection<T> target, IEnumerable<T> items)
        {
            target.Clear();
            foreach (var item in items)
            {
                target.Add(item);
            }
        }
    }
}
