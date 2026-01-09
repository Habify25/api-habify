using System.ComponentModel.DataAnnotations;

namespace Habify.Api.Dtos.Habits;

//what data is needed to update a habit
public class HabitUpdateDto
{
    public string? Name { get; set; } = null!;
    public string? Category { get; set; }
    public string? FrequencyType { get; set; }
    public int? TargetValue { get; set; }
    public TimeOnly? ReminderTime { get; set; }
    public bool? IsActive { get; set; }      
}
