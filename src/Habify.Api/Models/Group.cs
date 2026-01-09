using System.ComponentModel.DataAnnotations;

namespace Habify.Api.Models;

public class Group
{
    [Key]
    public int GroupId { get; set; } // Primary key

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!; // Group name
   
    [Required]
    [MaxLength(10)]
    public string InviteCode { get; set; } = null!; // Unique join code

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public List<UserGroup> Members { get; set; } = new();
}
