namespace CompeTournament.Backend.Groups
{
    using CompeTournament.Backend.Data;
    using CompeTournament.Backend.Data.Entities;
    using CompeTournament.Backend.Extensions;
    using System;

    public class GroupLog : IGroupLog
    {
        private const int MaxLength = 300;

        private readonly ApplicationDbContext _context;
        private readonly ICurrentUserFactory _currentUser;
        private readonly TimeProvider _clock;

        public GroupLog(ApplicationDbContext context, ICurrentUserFactory currentUser, TimeProvider clock)
        {
            _context = context;
            _currentUser = currentUser;
            _clock = clock;
        }

        public void Add(int groupId, string text)
        {
            _context.GroupLogEntries.Add(new GroupLogEntry
            {
                GroupId = groupId,
                ApplicationUserId = _currentUser.Get.UserId,
                Text = text.Length > MaxLength ? text[..MaxLength] : text,
                CreatedAt = _clock.GetUtcNow().UtcDateTime
            });
        }
    }
}
