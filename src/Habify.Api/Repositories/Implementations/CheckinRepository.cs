using Habify.Api.Data;
using Habify.Api.Models;
using Habify.Api.Dtos.Habits;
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

        public async Task<HabitStatsDto> GetHabitStatsAsync(int habitId)
        {
            var checkins = await _context.DailyCheckins
                .Where(dc => dc.HabitId == habitId)
                .OrderBy(dc => dc.Date)
                .ToListAsync();

            int totalCompletions = checkins.Count(dc => dc.Completed);

            int currentStreak = 0;
            int longestStreak = 0;
            int streak = 0;
            DateOnly? prevDate = null;

            foreach (var dc in checkins)
            {
                if (dc.Completed)
                {
                    if (prevDate == null || dc.Date == prevDate.Value.AddDays(1))
                    {
                        streak++;
                    }
                    else
                    {
                        streak = 1;
                    }

                    longestStreak = Math.Max(longestStreak, streak);
                    prevDate = dc.Date;
                }
                else
                {
                    streak = 0;
                    prevDate = null;
                }
            }

            currentStreak = streak;

            return new HabitStatsDto
            {
                TotalCompletions = totalCompletions,
                CurrentStreak = currentStreak,
                LongestStreak = longestStreak
            };
        }
    }
}