namespace CompeTournament.Backend.Controllers.Api
{
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Groups;
    using CompeTournament.Backend.Helpers;
    using CompeTournament.Shared;
    using CompeTournament.Shared.Groups;
    using CompeTournament.Shared.Tournaments;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    [Route("api/groups/{groupId:int}")]
    public class GroupAdminApiController : ApiControllerBase
    {
        private const int MaxPageSize = 50;

        private readonly ApplicationDbContext _context;
        private readonly IGroupAdminService _admin;
        private readonly IGroupAccessService _access;

        public GroupAdminApiController(ApplicationDbContext context, IGroupAdminService admin, IGroupAccessService access)
        {
            _context = context;
            _admin = admin;
            _access = access;
        }

        [HttpPut("settings")]
        public Task<IActionResult> Update(int groupId, GroupSettingsRequest request) =>
            RunAsync(groupId, GroupPermission.Manage, () => _admin.UpdateAsync(groupId, request));

        [HttpPut("members/{userId}/role")]
        public Task<IActionResult> SetRole(int groupId, string userId, SetRoleRequest request) =>
            RunAsync(groupId, GroupPermission.Manage, () => _admin.SetRoleAsync(groupId, userId, request.Role));

        [HttpPost("members/{userId}/unblock")]
        public Task<IActionResult> Unblock(int groupId, string userId) =>
            RunAsync(groupId, GroupPermission.Manage, () => _admin.UnblockAsync(groupId, userId));

        [HttpPost("members/{userId}/transfer")]
        public Task<IActionResult> Transfer(int groupId, string userId) =>
            RunAsync(groupId, GroupPermission.Own, () => _admin.TransferAsync(groupId, userId));

        [HttpPost("archive")]
        public Task<IActionResult> Archive(int groupId) =>
            RunAsync(groupId, GroupPermission.Own, () => _admin.ArchiveAsync(groupId));

        [HttpPost("leave")]
        public async Task<IActionResult> Leave(int groupId) => FromResult(await _admin.LeaveAsync(groupId, CurrentUserId));

        [HttpPost("invite/renew")]
        public async Task<ActionResult<GroupInviteDto>> RenewInvite(int groupId)
        {
            if (!await _access.CanAsync(groupId, User, GroupPermission.Manage))
            {
                return Denied();
            }

            var result = await _admin.RenewInviteAsync(groupId);
            return result.Succeeded ? Ok(new GroupInviteDto { GroupId = groupId, Code = result.Value }) : Failure(result);
        }

        [HttpGet("betting-rules")]
        public async Task<ActionResult<BettingRulesDto>> BettingRules(int groupId) =>
            await _access.CanViewAsync(groupId, User) ? Ok(await _admin.GetBettingRulesAsync(groupId)) : Denied();

        [HttpPut("betting-rules")]
        public Task<IActionResult> SaveBettingRules(int groupId, BettingRulesDto rules) =>
            RunAsync(groupId, GroupPermission.Manage, () => _admin.SaveBettingRulesAsync(groupId, rules));

        [HttpGet("log")]
        public async Task<ActionResult<PagedResult<GroupLogDto>>> Log(int groupId, int page = 1, int pageSize = 30)
        {
            if (await _access.GetRoleAsync(groupId, CurrentUserId) == null && !User.IsInRole("Admin"))
            {
                return Denied();
            }

            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, MaxPageSize);
            var entries = _context.GroupLogEntries.Where(l => l.GroupId == groupId);

            return Ok(new PagedResult<GroupLogDto>
            {
                Page = page,
                PageSize = pageSize,
                Total = await entries.CountAsync(),
                Items = await entries
                    .OrderByDescending(l => l.Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(l => new GroupLogDto
                    {
                        Id = l.Id,
                        AuthorName = l.ApplicationUser != null ? l.ApplicationUser.Name + " " + l.ApplicationUser.Lastname : "Sistema",
                        Text = l.Text,
                        CreatedAt = l.CreatedAt
                    })
                    .ToListAsync()
            });
        }

        private async Task<IActionResult> RunAsync(int groupId, GroupPermission permission, Func<Task<ServiceResult>> action) =>
            await _access.CanAsync(groupId, User, permission) ? FromResult(await action()) : Denied();

        private ObjectResult Denied() => StatusCode(403, new { message = "Tu rol en el grupo no permite hacer eso." });
    }
}
