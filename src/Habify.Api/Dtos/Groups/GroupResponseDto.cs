namespace Habify.Api.Dtos.Groups;

public class GroupResponseDto
{
    public int GroupId { get; set; }
    public string Name { get; set; } = null!;       // Group name
    public string InviteCode { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}
