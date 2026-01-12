using Habify.Api.Dtos.Dashboards;
using Habify.Api.Repositories.Interfaces;
using Habify.Api.Services.Interfaces;
using Habify.Api.Auth;

namespace Habify.Api.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IHabitRepository _habitRepository;
        private readonly UserContextService _userContext;

        public DashboardService(IHabitRepository habitRepository, UserContextService userContext)
        {
            _habitRepository = habitRepository;
            _userContext = userContext;
        }

        // Returns today's habits for the authenticated user,
        // including whether each habit has been completed today.
        public async Task<TodayDashboardResponseDto> GetTodayAsync()
        {
            var userId = _userContext.GetUserId();
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            // Repository returns only today's check-ins for each habit.
            var habits = (await _habitRepository.GetTodayHabitsAsync(userId, today)).ToList();

            var items = habits.Select(h =>
            {
                var todayCheckin = h.DailyCheckins.FirstOrDefault();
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

        // Returns a summary of the user's daily progress:
        // total habits, completed habits, remaining habits, and completion percentage.
        public async Task<DashboardSummaryDto> GetSummaryAsync()
        {
            var userId = _userContext.GetUserId();
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            // All habits owned by the user.
            var habits = (await _habitRepository.GetByUserAsync(userId)).ToList();

            // Habits with today's check-in data.
            var todayHabits = (await _habitRepository.GetTodayHabitsAsync(userId, today)).ToList();

            var completedToday = todayHabits.Count(h =>
                h.DailyCheckins.FirstOrDefault()?.Completed == true
            );

            var totalHabits = habits.Count;
            var remaining = totalHabits - completedToday;

            // Avoid division by zero.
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