using Habify.Api.Dtos.Habits;
using Habify.Api.Models;
using Habify.Api.Repositories.Interfaces;
using Habify.Api.Services.Interfaces;
using System.Linq;
using Habify.Api.Auth;

namespace Habify.Api.Services
{
    //this is we=here we define the business logic for habits, what can be done with them
    public class HabitService : IHabitService
    {
        private readonly IHabitRepository _habitRepository;
        private readonly UserContextService _userContext;

        // TEMP until auth
        // private const string TempUserId = "TEMP_USER_ID";
        // var userId = _currentUserService.UserId;  --> later when we have auth, it will look somethng like this

        //DI of the repository
        public HabitService(IHabitRepository habitRepository, UserContextService userContext)
        {
            _habitRepository = habitRepository;
            _userContext = userContext;
        }

        public async Task<IEnumerable<HabitResponseDto>> GetAllAsync()
        {            
            var userId = _userContext.GetUserId();
            // Example: filter to only active habits
            var habits = await _habitRepository.GetByUserAsync(userId);

            return habits
                .Where(h => h.IsActive)
                .Select(ToResponseDto); //we never return the model directly, we always map to a dto
        }

        public async Task<HabitResponseDto?> GetByIdAsync(int id)
        {
            var userId = _userContext.GetUserId();
            //making sure the habit belongs to the user
            var habit = await _habitRepository.GetByIdForUserAsync(id, userId);
            return habit == null ? null : ToResponseDto(habit);
        }
        

        public async Task<HabitResponseDto> CreateAsync(HabitCreateDto dto)
        {
            var habit = new Habit
            {
                UserId = _userContext.GetUserId(), //temp until auth, later will be from current user service

                //this is where we create a habit from the dto
                Name = dto.Name,
                Category = string.IsNullOrWhiteSpace(dto.Category) ? "General" : dto.Category,
                FrequencyType = string.IsNullOrWhiteSpace(dto.FrequencyType) ? "Daily" : dto.FrequencyType,
                TargetValue = dto.TargetValue,
                ReminderTime = dto.ReminderTime,

                //default values, set by the system
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _habitRepository.AddAsync(habit);

            return ToResponseDto(habit);  //we return the created habit as a response dto
        }

        //this can be done with patch as well, so we only update what is sent, not the whole object
        //we did patch like behavior here by checking each field
        public async Task<HabitResponseDto?> UpdateAsync(int id, HabitUpdateDto dto)
        {
            var userId = _userContext.GetUserId();
            var habit = await _habitRepository.GetByIdForUserAsync(id, userId);
            if (habit == null) return null;

            // Only update provided fields
            if (!string.IsNullOrWhiteSpace(dto.Name))
                habit.Name = dto.Name;

            if (!string.IsNullOrWhiteSpace(dto.Category))
                habit.Category = dto.Category;

            if (!string.IsNullOrWhiteSpace(dto.FrequencyType))
                habit.FrequencyType = dto.FrequencyType;

            if (dto.TargetValue.HasValue)
                habit.TargetValue = dto.TargetValue;

            // This sets or clears reminder time (simple behavior)
            if (dto.ReminderTime.HasValue)
                habit.ReminderTime = dto.ReminderTime;

            if (dto.IsActive.HasValue)
                habit.IsActive = dto.IsActive.Value;

            await _habitRepository.UpdateAsync(habit);

            return ToResponseDto(habit);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var userId = _userContext.GetUserId();
            var existing = await _habitRepository.GetByIdForUserAsync(id, userId);
            if (existing == null) return false;

            await _habitRepository.DeleteAsync(id);
            return true;
        }

        // Map entity -> response DTO (we never return EF models directly)  
        private static HabitResponseDto ToResponseDto(Habit h)
        {
            return new HabitResponseDto
            {
                HabitId = h.HabitId,
                Name = h.Name,
                Category = h.Category,
                FrequencyType = h.FrequencyType,
                TargetValue = h.TargetValue,
                ReminderTime = h.ReminderTime,
                IsActive = h.IsActive,
                CreatedAt = h.CreatedAt
            };
        }
    }
}
