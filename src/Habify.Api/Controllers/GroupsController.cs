using Microsoft.AspNetCore.Mvc;
using Habify.Api.Dtos.Groups;
using Habify.Api.Dtos.UserGroups;
using Habify.Api.Services.Interfaces;

namespace Habify.Api.Controllers
{
    [ApiController]
    [Route("api/v1/groups")]
    public class GroupsController : ControllerBase
    {
        private readonly IGroupService _groupService;
        private readonly IUserGroupService _userGroupService;
        private readonly ICheckinService _checkinService;

        public GroupsController(
            IGroupService groupService,
            IUserGroupService userGroupService,
            ICheckinService checkinService)
        {
            _groupService = groupService;
            _userGroupService = userGroupService;
            _checkinService = checkinService;
        }

        // POST /api/v1/groups
        [HttpPost]
        public async Task<IActionResult> CreateGroup([FromBody] GroupCreateDto dto)
        {
            var group = await _groupService.CreateGroupAsync(dto);
            return Ok(group);
        }

        // GET /api/v1/groups
        [HttpGet]
        public async Task<IActionResult> GetUserGroups()
        {
            // NEW: No userId parameter needed anymore.
            var groups = await _userGroupService.GetGroupsForUserAsync();
            return Ok(groups);
        }

        // POST /api/v1/groups/join
        [HttpPost("join")]
        public async Task<IActionResult> JoinGroup([FromBody] UserGroupJoinDto dto)
        {
            // Find group by invite code
            var group = await _groupService.GetByInviteCodeAsync(dto.InviteCode);
            if (group == null)
                return NotFound("Invalid invite code");

            // NEW: JoinGroupAsync now only takes groupId
            var success = await _userGroupService.JoinGroupAsync(group.GroupId);
            if (!success)
                return BadRequest("Could not join group");

            return Ok("User added to group");
        }

        // GET /api/v1/groups/{groupId}
        [HttpGet("{groupId}")]
        public async Task<IActionResult> GetGroupDetails(int groupId)
        {
            var group = await _groupService.GetByIdAsync(groupId);
            if (group == null)
                return NotFound();

            return Ok(group);
        }

        // GET /api/v1/groups/{groupId}/leaderboard/weekly
        [HttpGet("{groupId}/leaderboard/weekly")]
        public async Task<IActionResult> GetWeeklyLeaderboard(int groupId)
        {
            var leaderboard = await _checkinService.GetWeeklyLeaderboardAsync(groupId);
            return Ok(leaderboard);
        }

        // GET /api/v1/groups/{groupId}/leaderboard/monthly
        [HttpGet("{groupId}/leaderboard/monthly")]
        public async Task<IActionResult> GetMonthlyLeaderboard(int groupId)
        {
            var leaderboard = await _checkinService.GetMonthlyLeaderboardAsync(groupId);
            return Ok(leaderboard);
        }
    }
}