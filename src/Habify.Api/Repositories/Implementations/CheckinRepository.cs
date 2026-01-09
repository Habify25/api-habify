using Habify.Api.Data;
using Habify.Api.Models;
using Habify.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Habify.Api.Repositories.Implementations
{
    public class CheckinRepository : ICheckinRepository
    {
        private readonly HabifyDbContext _context;

        public CheckinRepository(HabifyDbContext context)
        {
            _context = context;
        }

        public async Task<DailyCheckin?> GetByIdAsync(int id)
        {
            return await _context.DailyCheckins
                .Include(c => c.Habit)
                .FirstOrDefaultAsync(c => c.DailyCheckinId == id);
        }

        public async Task<IEnumerable<DailyCheckin>> GetByHabitAsync(int habitId)
        {
            return await _context.DailyCheckins
                .Where(c => c.HabitId == habitId)
                .ToListAsync();
        }

        public async Task AddAsync(DailyCheckin checkin)
        {
            _context.DailyCheckins.Add(checkin);
            await _context.SaveChangesAsync();
        }
    }
}