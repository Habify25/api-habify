using System.ComponentModel.DataAnnotations;

namespace Habify.Api.Dtos.Groups;

public class GroupUpdateDto
{
    [Required(ErrorMessage = "Group name is required")]
    [StringLength(100, ErrorMessage = "Group name cannot exceed 100 characters")]
    public string Name { get; set; } = null!;     // Group name
}