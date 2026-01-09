namespace Habify.Api.Models;

public class Group
{
    public int GroupId { get; set; } // Primary key

    public string Name { get; set; } = null!; // Group name
    public string InviteCode { get; set; } = null!; // Unique join code

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public List<UserGroup> Members { get; set; } = new();
}
