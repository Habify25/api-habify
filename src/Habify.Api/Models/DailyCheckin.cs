using System.ComponentModel.DataAnnotations;

namespace Habify.Api.Models;

public class DailyCheckin
{
    [Key]
    public int DailyCheckinId { get; set; } // Primary key

    // Foreign key + navigation
    [Required]
    public int HabitId { get; set; }

    [Required]
    public Habit Habit { get; set; } = null!;

    // Core completion data
    [Required]
    public DateOnly Date { get; set; } // one per day per habit

    public bool Completed { get; set; } = true;

    [MaxLength(500)]
    public string? Notes { get; set; }

    // Optional photo proof - store as string path or URL
    public string? PhotoPath { get; set; }

    // Lifecycle
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
