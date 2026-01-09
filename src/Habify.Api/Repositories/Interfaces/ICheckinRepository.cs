using Habify.Api.Models;

namespace Habify.Api.Repositories.Interfaces
{
    public interface ICheckinRepository
    {
        Task<DailyCheckin?> GetByIdAsync(int id);
        Task<IEnumerable<DailyCheckin>> GetByHabitAsync(int habitId);
        Task AddAsync(DailyCheckin checkin);
    }
}