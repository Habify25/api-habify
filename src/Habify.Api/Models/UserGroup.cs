using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Habify.Api.Models;

public class UserGroup
{
    // Composite key
    [Required]
    public string UserId { get; set; } = null!; // Identity user id
    
    [Required]
    public int GroupId { get; set; }

    // Navigation
    [ForeignKey(nameof(GroupId))]
    public Group Group { get; set; } = null!;

    // Audit
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}
