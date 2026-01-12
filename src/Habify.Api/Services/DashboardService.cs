using Habify.Api.Dtos.Dashboards;
using Habify.Api.Repositories.Interfaces;
using Habify.Api.Services.Interfaces;

namespace Habify.Api.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IHabitRepository _habitRepository;

        // TEMP until auth
        private const string TempUserId = "TEMP_USER_ID";

        public DashboardService(IHabitRepository habitRepository)
        {
            _habitRepository = habitRepository;
        }

        public async Task<TodayDashboardResponseDto> GetTodayAsync()
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            var habits = (await _habitRepository.GetTodayHabitsAsync(TempUserId, today)).ToList();

            var items = habits.Select(h =>
            {
                var todayCheckin = h.DailyCheckins.FirstOrDefault(); // repo included only today's checkin
                var completedToday = todayCheckin?.Completed == true;

                return new TodayHabitItemDto
                {
                    HabitId = h.HabitId,
                    Name = h.Name,
                    Category = h.Category,
                    CompletedToday = completedToday
                };
            }).ToList();

            var completedCount = items.Count(x => x.CompletedToday);

            return new TodayDashboardResponseDto
            {
                TotalHabits = items.Count,
                CompletedHabits = completedCount,
                Habits = items
            };
        }

        public async Task<DashboardSummaryDto> GetSummaryAsync()
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            // Get all habits for the user
            var habits = (await _habitRepository.GetByUserAsync(TempUserId)).ToList();

            // Count today's completed habits
            var todayHabits = (await _habitRepository.GetTodayHabitsAsync(TempUserId, today)).ToList();

            var completedToday = todayHabits.Count(h =>
                h.DailyCheckins.FirstOrDefault()?.Completed == true
            );

            var totalHabits = habits.Count;
            var remaining = totalHabits - completedToday;

            // Avoid division by zero
            var percentage = totalHabits == 0
                ? 0
                : (int)Math.Round((double)completedToday / totalHabits * 100);

            return new DashboardSummaryDto
            {
                TotalHabits = totalHabits,
                CompletedToday = completedToday,
                RemainingHabits = remaining,
                CompletionPercentage = percentage
            };
        }
    }
}
