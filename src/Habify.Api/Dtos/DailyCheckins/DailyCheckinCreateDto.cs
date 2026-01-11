using System.ComponentModel.DataAnnotations;

namespace Habify.Api.Dtos.DailyCheckins;

//Which habit?
// For which day?
// Completed or not?
// Optional notes
// Optional photo reference

public class DailyCheckinCreateDto
{
    // [Required(ErrorMessage = "HabitId is required")]
    // public int HabitId { get; set; } //so like which habit is being checked in for
   
    // Core completion data
    [Required(ErrorMessage = "Date is required")]
    public DateOnly Date { get; set; } // one per day per habit
   
    public bool Completed { get; set; } //= true; ,, by default when creating a checkin, its completed, but we can change it later
    //now the user must explicitly set it to true or false, no default value
    
    [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
    public string? Notes { get; set; }

    // Optional photo proof
    // public string? PhotoPath { get; set; } 
}


