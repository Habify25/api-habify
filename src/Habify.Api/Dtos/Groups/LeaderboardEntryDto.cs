namespace Habify.Api.Dtos.Groups
{
    public class LeaderboardEntryDto
    {
        public string UserId { get; set; } = default!;
        public int CheckinCount { get; set; }
    }
}