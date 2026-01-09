using Habify.Api.Models;
using Habify.Api.Dtos.Habits;

namespace Habify.Api.Repositories.Interfaces
{
    public interface ICheckinRepository
    {
        Task<DailyCheckin?> GetByIdAsync(int id);
        Task<IEnumerable<DailyCheckin>> GetByHabitAsync(int habitId);
        Task AddAsync(DailyCheckin checkin);

        // Day 4: Stats query
        Task<HabitStatsDto> GetHabitStatsAsync(int habitId);
    }
}