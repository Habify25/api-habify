using Habify.Api.Data;
using Habify.Api.Models;
using Habify.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Habify.Api.Repositories.Implementations
{
    public class HabitRepository : IHabitRepository
    {
        private readonly HabifyDbContext _context;

        public HabitRepository(HabifyDbContext context)
        {
            _context = context;
        }

        public async Task<Habit?> GetByIdAsync(int id)
        {
            return await _context.Habits
                .Include(h => h.DailyCheckins)
                .FirstOrDefaultAsync(h => h.HabitId == id);
        }

        public async Task<IEnumerable<Habit>> GetByUserAsync(string userId)
        {
            return await _context.Habits
                .Where(h => h.UserId == userId)
                .ToListAsync();
        }

        //adding a new habit to the database
        public async Task AddAsync(Habit habit)
        {
            _context.Habits.Add(habit);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Habit habit)
        {
            _context.Habits.Update(habit);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var habit = await _context.Habits.FindAsync(id);
            if (habit != null)
            {
                _context.Habits.Remove(habit);
                await _context.SaveChangesAsync();
            }
        }


        //this is going to get today's habits for a user, used in the dashboard     
        public async Task<IEnumerable<Habit>> GetTodayHabitsAsync(string userId, DateOnly today)
        {
            return await _context.Habits
                .Where(h => h.UserId == userId && h.IsActive)
                .OrderBy(h => h.CreatedAt)
                .Include(h => h.DailyCheckins.Where(dc => dc.Date == today))
                .ToListAsync();
        }

        //only return the habit if it belongs to the user
        public async Task<Habit?> GetByIdForUserAsync(int id, string userId)
        {
            return await _context.Habits
                .Include(h => h.DailyCheckins)
                .FirstOrDefaultAsync(h =>
                    h.HabitId == id &&
                    h.UserId == userId
                );
        }
    }
}