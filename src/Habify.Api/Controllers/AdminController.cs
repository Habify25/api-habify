using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Habify.Api.Repositories.Interfaces;

namespace Habify.Api.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/v1/admin")]
    public class AdminController : ControllerBase
    {
        private readonly IUserGroupRepository _userGroupRepository;

        public AdminController(IUserGroupRepository userGroupRepository)
        {
            _userGroupRepository = userGroupRepository;
        }

        // GET /api/v1/admin/groups/{groupId}/members/count
        [HttpGet("groups/{groupId:int}/members/count")]
        public async Task<IActionResult> GetGroupMemberCount(int groupId)
        {
            var count = await _userGroupRepository.CountMembersAsync(groupId);

            return Ok(new
            {
                GroupId = groupId,
                MemberCount = count
            });
        }
    }
}
