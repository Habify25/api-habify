namespace Habify.Api.Models;

public class UserGroup
{
    // Composite key
    public string UserId { get; set; } = null!; // Identity user id
    public int GroupId { get; set; }

    // Navigation
    public Group Group { get; set; } = null!;

    // Audit
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}
