namespace Habify.Api.Dtos.DailyCheckins;
public class DailyCheckinUpdateDto
{
    public bool Completed { get; set; } = true;
    public string? Notes { get; set; }

    // Optional photo proof
    public string? PhotoPath { get; set; }
}
