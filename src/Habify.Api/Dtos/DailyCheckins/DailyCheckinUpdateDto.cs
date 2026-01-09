using System.ComponentModel.DataAnnotations;

namespace Habify.Api.Dtos.DailyCheckins;
public class DailyCheckinUpdateDto
{
    public bool Completed { get; set; } = true;

    [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
    public string? Notes { get; set; }

    // Optional photo proof
    public string? PhotoPath { get; set; }
}
