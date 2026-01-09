namespace Habify.Api.Dtos.Habits;

//what data is sent back to the client when requesting habit information
public class HabitResponseDto
{
    public int HabitId { get; set; }
    public string Name { get; set; } = null!;
    public string Category { get; set; } = "General";
    public string FrequencyType { get; set; } = "Daily";
    public int? TargetValue { get; set; }
    public TimeOnly? ReminderTime { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
