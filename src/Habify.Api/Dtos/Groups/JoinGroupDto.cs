using System.ComponentModel.DataAnnotations;

namespace Habify.Api.Dtos.Groups;

public class JoinGroupDto
{
    [Required(ErrorMessage = "Invite code is required")]
    [StringLength(10, ErrorMessage = "Invite code cannot exceed 10 characters")]
    public string InviteCode { get; set; } = null!;    // Invite code to join the group
}