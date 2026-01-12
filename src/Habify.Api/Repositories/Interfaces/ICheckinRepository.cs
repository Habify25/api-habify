using Habify.Api.Models;
using Habify.Api.Dtos.Habits;

namespace Habify.Api.Repositories.Interfaces
{
    public interface ICheckinRepository
    {
        //Get
        Task<DailyCheckin?> GetByIdAsync(int id);
        Task<IEnumerable<DailyCheckin>> GetByHabitAsync(int habitId);
        Task<DailyCheckin?> GetByHabitAndDateAsync(int habitId, DateOnly date);
        Task<IEnumerable<DailyCheckin>> GetByHabitInRangeAsync(int habitId, DateOnly from, DateOnly to);
        Task AddAsync(DailyCheckin checkin);  //create
        Task UpdateAsync(DailyCheckin checkin); //update
        Task DeleteAsync(int checkinId); //detele
        Task<int> CountCompletedForUserAsync(string userId, DateOnly from, DateOnly to); //for stats
    }
}