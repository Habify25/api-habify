using Habify.Api.Data;
using Habify.Api.Models;
using Habify.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Habify.Api.Repositories.Implementations
{
    public class GroupRepository : IGroupRepository
    {
        private readonly HabifyDbContext _context;
        private static readonly Random _random = new();

        public GroupRepository(HabifyDbContext context)
        {
            _context = context;
        }

        public async Task<Group?> GetByIdAsync(int id)
        {
            return await _context.Groups
                .Include(g => g.Members)
                .FirstOrDefaultAsync(g => g.GroupId == id);
        }

        public async Task<Group?> GetByInviteCodeAsync(string inviteCode)
        {
            return await _context.Groups
                .Include(g => g.Members)
                .FirstOrDefaultAsync(g => g.InviteCode == inviteCode);
        }

        public async Task<IEnumerable<Group>> GetAllAsync()
        {
            return await _context.Groups
                .Include(g => g.Members)
                .ToListAsync();
        }

        // all groups where this user is a member
        public async Task<IEnumerable<Group>> GetByUserAsync(string userId)
        {
            return await _context.Groups
                .Include(g => g.Members)
                .Where(g => g.Members.Any(m => m.UserId == userId))
                .ToListAsync();
        }

        public async Task AddAsync(Group group)
        {
            _context.Groups.Add(group);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Group group)
        {
            _context.Groups.Update(group);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var group = await _context.Groups.FindAsync(id);
            if (group != null)
            {
                _context.Groups.Remove(group);
                await _context.SaveChangesAsync();
            }
        }

        // generate a unique 6–10 character invite code
        public async Task<string> GenerateInviteCodeAsync()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            while (true)
            {
                var code = new string(
                    Enumerable.Range(0, 6)
                        .Select(_ => chars[_random.Next(chars.Length)])
                        .ToArray());

                var exists = await _context.Groups.AnyAsync(g => g.InviteCode == code);
                if (!exists)
                    return code;
            }
        }

        // add user to group if not already a member
        public async Task AddUserToGroupAsync(string userId, int groupId)
        {
            var exists = await _context.UserGroups
                .AnyAsync(ug => ug.UserId == userId && ug.GroupId == groupId);

            if (exists)
                return;

            var userGroup = new UserGroup
            {
                UserId = userId,
                GroupId = groupId,
                JoinedAt = DateTime.UtcNow
            };

            _context.UserGroups.Add(userGroup);
            await _context.SaveChangesAsync();
        }
    }
}