namespace Habify.Api.Dtos.Groups
{
    public class GroupMemberDto
    {
        public string UserId { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public DateTime JoinedAt { get; set; }
    }
}