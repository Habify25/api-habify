using Habify.Api.Dtos.Habits;

namespace Habify.Api.Services.Interfaces
{
    public interface IHabitService
    {
        Task<IEnumerable<HabitResponseDto>> GetAllAsync(); // temp user until auth
        Task<HabitResponseDto?> GetByIdAsync(int id);

        Task<HabitResponseDto> CreateAsync(HabitCreateDto dto);
        Task<HabitResponseDto?> UpdateAsync(int id, HabitUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
