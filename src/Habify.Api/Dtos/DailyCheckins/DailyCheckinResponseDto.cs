namespace Habify.Api.Dtos.DailyCheckins;

public class DailyCheckinResponseDto
{ 
    public int CheckinId { get; set; } //pk
    public int HabitId { get; set; } //relation
    public DateOnly Date { get; set; }              // one per day per habit
    public bool Completed { get; set; } 
    public string? Notes { get; set; }

    // Optional photo proof
    public string? PhotoPath { get; set; }
    // Lifecycle
    public DateTime CreatedAt { get; set; } 
}