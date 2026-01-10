namespace Habify.Api.Dtos.Habits;

public class HabitStatsDto
{
    public int TotalCompletions { get; set; } 
    public int CurrentStreak { get; set; } 
    public int LongestStreak { get; set; } 
}