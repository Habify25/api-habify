using System.Collections.Generic;

namespace Habify.Api.Dtos.Dashboards;

public class TodayDashboardResponseDto
{
   public int TotalHabits { get; set; }
    public int CompletedHabits { get; set; }

    // Computed, not stored
    public int LeftHabits => TotalHabits - CompletedHabits;

    public List<TodayHabitItemDto> Habits { get; set; } = new();
}
