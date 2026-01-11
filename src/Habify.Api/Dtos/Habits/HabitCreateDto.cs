using System.ComponentModel.DataAnnotations;

namespace Habify.Api.Dtos.Habits;

//what data is needed to create a habit, so like a form so the user can fill it out
public class HabitCreateDto
{
    [Required(ErrorMessage = "Habit name is required")]
    [MaxLength(100, ErrorMessage = "Habit name cannot exceed 100 characters")]
    public string Name { get; set; } = null!;

    [StringLength(50, ErrorMessage = "Category cannot exceed 50 characters")]
    public string? Category { get; set; }          // optional, good for organizing habits, like fitness, productivity, etc

    [StringLength(20, ErrorMessage = "Frequency type cannot exceed 20 characters")]
    //can this be an enum? its better for the user to choose from a set of options, but for now we keep it simple
    //now it can write random things
    public string? FrequencyType { get; set; }     // optional, but good for tracking

    [Range(1, int.MaxValue, ErrorMessage = "Target value must be a positive integer")]
    public int? TargetValue { get; set; }           // optional, like 10, 20, mins, sec, etc
    
    public TimeOnly? ReminderTime { get; set; }
}

