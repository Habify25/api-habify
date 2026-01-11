namespace Habify.Api.Dtos.Habits;

public class HabitStatsDto
{
    public int TotalCompleted { get; set; }
    public int CompletedThisMonth { get; set; }

    public int CurrentStreak { get; set; }
    public int LongestStreak { get; set; }
}