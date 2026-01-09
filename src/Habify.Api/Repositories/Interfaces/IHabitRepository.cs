using Habify.Api.Models;

namespace Habify.Api.Repositories.Interfaces
{
    public interface IHabitRepository
    {
        Task<Habit?> GetByIdAsync(int id);
        Task<IEnumerable<Habit>> GetByUserAsync(string userId);
        Task AddAsync(Habit habit);
        Task UpdateAsync(Habit habit);
        Task DeleteAsync(int id);

        // Day 4: Dashboard query
        Task<IEnumerable<Habit>> GetTodayHabitsAsync(string userId, DateOnly today);
    }
}