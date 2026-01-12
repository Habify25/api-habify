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

        //returns all check-ins for a habit.
        public async Task<IEnumerable<DailyCheckin>> GetByHabitAsync(int habitId)
        {
            return await _context.DailyCheckins
                .Where(c => c.HabitId == habitId)
                .OrderBy(c => c.Date)
                .ToListAsync();
        }

         // returns the check-in for a specific habit on a specific day, if it exists.
        public async Task<DailyCheckin?> GetByHabitAndDateAsync(int habitId, DateOnly date)
        {
            return await _context.DailyCheckins
                .FirstOrDefaultAsync(c => c.HabitId == habitId && c.Date == date);
        }

        // returns check-ins within a date range for a habit
        //ex. from 2023-01-01 to 2023-01-31 for habitId 1 (make bed)
        public async Task<IEnumerable<DailyCheckin>> GetByHabitInRangeAsync(int habitId, DateOnly from, DateOnly to)
        {
            return await _context.DailyCheckins
                .Where(c => c.HabitId == habitId && c.Date >= from && c.Date <= to)
                .OrderBy(c => c.Date)
                .ToListAsync();
        }

        // public async Task<HabitStatsDto> GetHabitStatsAsync(int habitId)
        // {
        //     var checkins = await _context.DailyCheckins
        //         .Where(dc => dc.HabitId == habitId)
        //         .OrderBy(dc => dc.Date)
        //         .ToListAsync();

        //     int totalCompletions = checkins.Count(dc => dc.Completed);

        //     int currentStreak = 0;
        //     int longestStreak = 0;
        //     int streak = 0;
        //     DateOnly? prevDate = null;

        //     foreach (var dc in checkins)
        //     {
        //         if (dc.Completed)
        //         {
        //             if (prevDate == null || dc.Date == prevDate.Value.AddDays(1))
        //             {
        //                 streak++;
        //             }
        //             else
        //             {
        //                 streak = 1;
        //             }

        //             longestStreak = Math.Max(longestStreak, streak);
        //             prevDate = dc.Date;
        //         }
        //         else
        //         {
        //             streak = 0;
        //             prevDate = null;
        //         }
        //     }

        //     currentStreak = streak;

        //     return new HabitStatsDto
        //     {
        //         TotalCompletions = totalCompletions,
        //         CurrentStreak = currentStreak,
        //         LongestStreak = longestStreak
        //     };
        // }


        public async Task AddAsync(DailyCheckin checkin)
        {
            _context.DailyCheckins.Add(checkin);
            await _context.SaveChangesAsync();
        }

        //added for update checkin
         public async Task UpdateAsync(DailyCheckin checkin)
        {
            _context.DailyCheckins.Update(checkin);
            await _context.SaveChangesAsync();
        }

        //added for delete checkin
        public async Task DeleteAsync(int checkinId)
        {
            var existing = await _context.DailyCheckins.FindAsync(checkinId);
            if (existing == null) return;

            _context.DailyCheckins.Remove(existing);
            await _context.SaveChangesAsync();
        }

        public async Task<int> CountCompletedForUserAsync(string userId, DateOnly from, DateOnly to)
        {
            return await _context.DailyCheckins
                .Where(c => c.Completed)
                .Where(c => c.Date >= from && c.Date <= to)
                .Where(c => c.Habit.UserId == userId) // join through navigation property
                .CountAsync();
        }
    }
}