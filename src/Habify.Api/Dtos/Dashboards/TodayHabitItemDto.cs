namespace Habify.Api.Dtos.Dashboards;

public class TodayHabitItemDto
{
    public int HabitId { get; set; }
    public string Name { get; set; } = null!;
    public bool CompletedToday { get; set; }
    public string Category { get; set; } = "General";
}