namespace CompeTournament.Backend.Groups
{
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Backend.Helpers;
    using CompeTournament.Shared.Groups;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class GroupAdminService : IGroupAdminService
    {
        private readonly ApplicationDbContext _context;
        private readonly IGroupLog _log;
        private readonly TimeProvider _clock;

        public GroupAdminService(ApplicationDbContext context, IGroupLog log, TimeProvider clock)
        {
            _context = context;
            _log = log;
            _clock = clock;
        }

        public async Task<ServiceResult> UpdateAsync(int groupId, GroupSettingsRequest request)
        {
            var group = await _context.Groups.FirstOrDefaultAsync(g => g.Id == groupId);
            if (group == null)
            {
                return Missing();
            }

            group.Name = request.Name.Trim();
            group.Requirements = request.Requirements?.Trim();
            group.IsPublic = request.IsPublic;
            group.JoinMode = request.JoinMode;
            group.PredictionCutoffMinutes = request.PredictionCutoffMinutes;
            _log.Add(groupId, "Cambió los datos del grupo");
            await _context.SaveChangesAsync();
            return ServiceResult.Ok();
        }

        public async Task<ServiceResult> SetRoleAsync(int groupId, string userId, GroupRole role)
        {
            var member = await MemberAsync(groupId, userId);
            if (member == null || !member.IsAccepted || member.IsBlocked)
            {
                return ServiceResult.Fail(ServiceError.NotFound, "La persona no es miembro de este grupo.");
            }

            if (member.Role == GroupRole.Owner || role == GroupRole.Owner)
            {
                return ServiceResult.Fail(ServiceError.Invalid, "Para cambiar de dueño hay que transferir el grupo.");
            }

            member.Role = role;
            _log.Add(groupId, $"{member.ApplicationUser.FullName} ahora es {role.Label().ToLowerInvariant()}");
            await _context.SaveChangesAsync();
            return ServiceResult.Ok();
        }

        public async Task<ServiceResult> TransferAsync(int groupId, string userId)
        {
            var next = await MemberAsync(groupId, userId);
            if (next == null || !next.IsAccepted || next.IsBlocked)
            {
                return ServiceResult.Fail(ServiceError.NotFound, "La persona no es miembro de este grupo.");
            }

            var owners = await _context.GroupUsers.Where(gu => gu.GroupId == groupId && gu.Role == GroupRole.Owner).ToListAsync();
            owners.ForEach(o => o.Role = GroupRole.Admin);
            next.Role = GroupRole.Owner;
            _log.Add(groupId, $"Le pasó el grupo a {next.ApplicationUser.FullName}");
            await _context.SaveChangesAsync();
            return ServiceResult.Ok();
        }

        public async Task<ServiceResult> UnblockAsync(int groupId, string userId)
        {
            var member = await MemberAsync(groupId, userId);
            if (member == null || !member.IsBlocked)
            {
                return ServiceResult.Fail(ServiceError.NotFound, "Esa persona no está bloqueada en este grupo.");
            }

            member.IsBlocked = false;
            _log.Add(groupId, $"Desbloqueó a {member.ApplicationUser.FullName}");
            await _context.SaveChangesAsync();
            return ServiceResult.Ok();
        }

        public async Task<ServiceResult> LeaveAsync(int groupId, string userId)
        {
            var member = await MemberAsync(groupId, userId);
            if (member == null || member.IsBlocked)
            {
                return ServiceResult.Fail(ServiceError.NotFound, "No perteneces a este grupo.");
            }

            if (member.Role == GroupRole.Owner)
            {
                return ServiceResult.Fail(ServiceError.Conflict, "Pásale el grupo a otra persona antes de salir.");
            }

            member.IsAccepted = false;
            member.Role = GroupRole.Member;
            _log.Add(groupId, $"{member.ApplicationUser.FullName} salió del grupo");
            await _context.SaveChangesAsync();
            return ServiceResult.Ok();
        }

        public async Task<ServiceResult> ArchiveAsync(int groupId)
        {
            var group = await _context.Groups.FirstOrDefaultAsync(g => g.Id == groupId);
            if (group == null)
            {
                return Missing();
            }

            if (await _context.Bets.AnyAsync(b => b.GroupId == groupId && b.Status == CompeTournament.Shared.Bets.BetStatus.Open))
            {
                return ServiceResult.Fail(ServiceError.Conflict, "Hay jugadas abiertas. Ciérralas o espera el resultado antes de archivar el grupo.");
            }

            group.ArchivedAt = _clock.GetUtcNow().UtcDateTime;
            _log.Add(groupId, "Archivó el grupo");
            await _context.SaveChangesAsync();
            return ServiceResult.Ok();
        }

        public async Task<ServiceResult<string>> RenewInviteAsync(int groupId)
        {
            var group = await _context.Groups.FirstOrDefaultAsync(g => g.Id == groupId);
            if (group == null)
            {
                return ServiceResult<string>.From(Missing());
            }

            group.InviteCode = InviteCodeGenerator.Generate();
            _log.Add(groupId, "Cambió el código de invitación");
            await _context.SaveChangesAsync();
            return ServiceResult<string>.Ok(group.InviteCode);
        }

        public async Task<BettingRulesDto> GetBettingRulesAsync(int groupId)
        {
            return await _context.GroupBettingRules
                .Where(r => r.GroupId == groupId)
                .Select(r => new BettingRulesDto
                {
                    Enabled = r.Enabled,
                    OfficialEvents = r.OfficialEvents,
                    LiveEnabled = r.LiveEnabled,
                    CashOutEnabled = r.CashOutEnabled,
                    EarlyPayoutEnabled = r.EarlyPayoutEnabled,
                    DominicanParlay = r.DominicanParlay,
                    HideBetsUntilStart = r.HideBetsUntilStart,
                    MinStake = r.MinStake,
                    MaxStake = r.MaxStake,
                    MaxPayout = r.MaxPayout,
                    WeeklyRefill = r.WeeklyRefill
                })
                .FirstOrDefaultAsync() ?? new BettingRulesDto();
        }

        public async Task<ServiceResult> SaveBettingRulesAsync(int groupId, BettingRulesDto rules)
        {
            if (rules.MinStake > rules.MaxStake)
            {
                return ServiceResult.Fail(ServiceError.Invalid, "La jugada mínima no puede pasar de la máxima.");
            }

            var group = await _context.Groups.FirstOrDefaultAsync(g => g.Id == groupId);
            if (group == null)
            {
                return Missing();
            }

            var current = await _context.GroupBettingRules.FirstOrDefaultAsync(r => r.GroupId == groupId);
            if (current == null)
            {
                current = new GroupBettingRules { GroupId = groupId };
                _context.GroupBettingRules.Add(current);
            }

            var changes = Changes(current, rules);
            current.Enabled = rules.Enabled;
            current.OfficialEvents = rules.OfficialEvents;
            current.LiveEnabled = rules.LiveEnabled;
            current.CashOutEnabled = rules.CashOutEnabled;
            current.EarlyPayoutEnabled = rules.EarlyPayoutEnabled;
            current.DominicanParlay = rules.DominicanParlay;
            current.HideBetsUntilStart = rules.HideBetsUntilStart;
            current.MinStake = rules.MinStake;
            current.MaxStake = rules.MaxStake;
            current.MaxPayout = rules.MaxPayout;
            current.WeeklyRefill = rules.WeeklyRefill;
            current.UpdatedAt = _clock.GetUtcNow().UtcDateTime;
            current.Version++;
            group.CreditsEnabled |= rules.Enabled;

            if (changes.Count > 0)
            {
                _log.Add(groupId, $"Cambió las reglas de juego: {string.Join(", ", changes)}");
            }

            await _context.SaveChangesAsync();
            return ServiceResult.Ok();
        }

        private static List<string> Changes(GroupBettingRules current, BettingRulesDto next)
        {
            var changes = new List<string>();
            Compare("jugadas del grupo", current.Enabled, next.Enabled);
            Compare("eventos oficiales", current.OfficialEvents, next.OfficialEvents);
            Compare("jugadas en vivo", current.LiveEnabled, next.LiveEnabled);
            Compare("cierre anticipado", current.CashOutEnabled, next.CashOutEnabled);
            Compare("pago por ventaja", current.EarlyPayoutEnabled, next.EarlyPayoutEnabled);
            Compare("combinadas a la dominicana", current.DominicanParlay, next.DominicanParlay);
            Compare("jugadas ocultas hasta el inicio", current.HideBetsUntilStart, next.HideBetsUntilStart);
            CompareAmount("mínimo", current.MinStake, next.MinStake);
            CompareAmount("máximo", current.MaxStake, next.MaxStake);
            CompareAmount("premio máximo", current.MaxPayout, next.MaxPayout);
            CompareAmount("recarga semanal", current.WeeklyRefill, next.WeeklyRefill);
            return changes;

            void Compare(string name, bool before, bool after)
            {
                if (before != after)
                {
                    changes.Add($"{name} {(after ? "sí" : "no")}");
                }
            }

            void CompareAmount(string name, long before, long after)
            {
                if (before != after)
                {
                    changes.Add($"{name} {after:N0}");
                }
            }
        }

        private Task<GroupUser> MemberAsync(int groupId, string userId)
        {
            return _context.GroupUsers
                .Include(gu => gu.ApplicationUser)
                .FirstOrDefaultAsync(gu => gu.GroupId == groupId && gu.ApplicationUserId == userId);
        }

        private static ServiceResult Missing() => ServiceResult.Fail(ServiceError.NotFound, "El grupo no existe.");
    }
}
