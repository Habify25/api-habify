using Habify.Api.Data;
using Habify.Api.Models;
using Habify.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Habify.Api.Repositories.Implementations
{
    public class UserGroupRepository : IUserGroupRepository
    {
        private readonly HabifyDbContext _context;

        public UserGroupRepository(HabifyDbContext context)
        {
            _context = context;
        }

        public async Task<bool> IsMemberAsync(string userId, int groupId)
        {
            return await _context.UserGroups
                .AnyAsync(ug => ug.UserId == userId && ug.GroupId == groupId);
        }

        public async Task AddUserAsync(string userId, int groupId)
        {
            if (await IsMemberAsync(userId, groupId))
                return;

            var entry = new UserGroup
            {
                UserId = userId,
                GroupId = groupId,
                JoinedAt = DateTime.UtcNow
            };

            _context.UserGroups.Add(entry);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveUserAsync(string userId, int groupId)
        {
            var entry = await _context.UserGroups
                .FirstOrDefaultAsync(ug => ug.UserId == userId && ug.GroupId == groupId);

            if (entry == null)
                return;

            _context.UserGroups.Remove(entry);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Group>> GetGroupsForUserAsync(string userId)
        {
            return await _context.Groups
                .Include(g => g.Members)
                .Where(g => g.Members.Any(m => m.UserId == userId))
                .ToListAsync();
        }

        public async Task<IEnumerable<UserGroup>> GetMembersForGroupAsync(int groupId)
        {
            return await _context.UserGroups
                .Where(ug => ug.GroupId == groupId)
                .ToListAsync();
        }

        public async Task<int> CountMembersAsync(int groupId)
        {
            return await _context.UserGroups
                .Where(ug => ug.GroupId == groupId)
                .CountAsync();
        }
    }
}