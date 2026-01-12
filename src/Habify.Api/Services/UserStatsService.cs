using Habify.Api.Dtos.Stats;
using Habify.Api.Repositories.Interfaces;
using Habify.Api.Services.Interfaces;
using Habify.Api.Auth;

namespace Habify.Api.Services
{
    public class UserStatsService : IUserStatsService
    {
        private readonly ICheckinRepository _checkinRepository;
        private readonly UserContextService _userContext;

        // TEMP until auth
        // private const string TempUserId = "TEMP_USER_ID";

        public UserStatsService(ICheckinRepository checkinRepository, UserContextService userContext)
        {
            _checkinRepository = checkinRepository;
            _userContext = userContext;
        }

        public async Task<UserStatsResponseDto> GetStatsForUserAsync()
        {
            var userId = _userContext.GetUserId();
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            // Weekly range (Monday → today)
            var startOfWeek = today.AddDays(-(int)today.DayOfWeek);

            // Monthly range (1st → today)
            var startOfMonth = new DateOnly(today.Year, today.Month, 1);

            // Count points
            var weekly = await _checkinRepository.CountCompletedForUserAsync(
                userId, startOfWeek, today);

            var monthly = await _checkinRepository.CountCompletedForUserAsync(
                userId, startOfMonth, today);

            var total = await _checkinRepository.CountCompletedForUserAsync(
                userId, DateOnly.MinValue, today);

            // Level formula (simple example)
            var level = total / 100;

            return new UserStatsResponseDto
            {
                WeeklyPoints = weekly,
                MonthlyPoints = monthly,
                TotalPoints = total,
                Level = level
            };
        }
        
    }
}