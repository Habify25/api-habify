using Habify.Api.Data;
using Habify.Api.Models;
using Habify.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Habify.Api.Repositories.Implementations
{
    public class GroupRepository : IGroupRepository
    {
        private readonly HabifyDbContext _context;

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

        public async Task AddAsync(Group group)
        {
            _context.Groups.Add(group);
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
    }
}