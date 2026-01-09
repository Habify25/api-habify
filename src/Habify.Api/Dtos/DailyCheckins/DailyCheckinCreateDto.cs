namespace DHabify.Api.Dtos.DailyCheckins;

//Which habit?
// For which day?
// Completed or not?
// Optional notes
// Optional photo reference

public class DailyCheckinCreateDto
{
    public int HabitId { get; set; } //so like which habit is being checked in for
    // Core completion data
    public DateOnly Date { get; set; }              // one per day per habit
    public bool Completed { get; set; } = true;
    public string? Notes { get; set; }
    // Optional photo proof
    public string? PhotoPath { get; set; } //why is this string?
    //this should be modified
}


