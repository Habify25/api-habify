namespace Habify.Api.Models;

public class DailyCheckin
{
    public int DailyCheckinId { get; set; } // Primary key

    // Foreign key + navigation
    public int HabitId { get; set; }
    public Habit Habit { get; set; } = null!;

    // Core completion data
    public DateOnly Date { get; set; } // one per day per habit
    public bool Completed { get; set; } = true;
    public string? Notes { get; set; }

    // Optional photo proof
    public string? PhotoPath { get; set; }

    // Lifecycle
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
