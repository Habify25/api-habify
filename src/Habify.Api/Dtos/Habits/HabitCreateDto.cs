namespace Habify.Api.Dtos.Habits;

//what data is needed to create a habit, so like a form so the user can fill it out
public class HabitCreateDto
{
    public string Name { get; set; } = null!;
    public string? Category { get; set; }          // optional, good for organizing habits, like fitness, productivity, etc
    public string? FrequencyType { get; set; }     // optional, but good for tracking
    public int? TargetValue { get; set; }           // optional, like 10, 20, mins, sec, etc
    public TimeOnly? ReminderTime { get; set; }
}

