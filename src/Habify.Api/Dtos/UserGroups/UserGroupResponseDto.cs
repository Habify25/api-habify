namespace Habify.Api.Dtos.UserGroups
{
    public class UserGroupResponseDto
    {
    public string UserId { get; set; } = null!;   // Identity user id
    public int GroupId { get; set; }
    public DateTime JoinedAt { get; set; }
    }
}