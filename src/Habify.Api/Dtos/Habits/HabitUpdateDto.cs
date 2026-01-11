using System.ComponentModel.DataAnnotations;

namespace Habify.Api.Dtos.Habits;

//what data is needed to update a habit
public class HabitUpdateDto
{
    [StringLength(100, ErrorMessage = "Habit name cannot exceed 100 characters")]
    public string? Name { get; set; } //we dont need null! because its optional here, we already have string? 

    [StringLength(50, ErrorMessage = "Category cannot exceed 50 characters")]
    public string? Category { get; set; }

    [StringLength(20, ErrorMessage = "Frequency type cannot exceed 20 characters")]
    public string? FrequencyType { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Target value must be a positive integer")]
    public int? TargetValue { get; set; }

    public TimeOnly? ReminderTime { get; set; }
    
    public bool? IsActive { get; set; }      
}
