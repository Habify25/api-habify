using System.ComponentModel.DataAnnotations;

namespace Habify.Api.Models;

public class Habit
{
    [Key]
    public int HabitId { get; set; }

    // Ownership: tied to ASP.NET Identity user
    [Required]
    public string UserId { get; set; } = null!;

    // Core descriptors
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [MaxLength(50)]
    public string Category { get; set; } = "General"; // e.g., Health, Study, Fitness

    // Optional cadence and target
    [MaxLength(20)]
    public string FrequencyType { get; set; } = "Daily"; // "Daily" or "WeeklyX"
    public int? TargetValue { get; set; } // minutes, glasses, steps...

    // Convenience features
    public TimeOnly? ReminderTime { get; set; }

    // Lifecycle
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public List<DailyCheckin> DailyCheckins { get; set; } = new();
}