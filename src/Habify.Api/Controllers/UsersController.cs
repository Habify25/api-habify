using Habify.Api.Dtos.Stats;
using Habify.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;


namespace Habify.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/v1/users")]
    public class UsersController : ControllerBase
    {
        private readonly IUserStatsService _userStatsService;

        public UsersController(IUserStatsService userStatsService)
        {
            _userStatsService = userStatsService;
        }

        // GET /api/v1/users/me/stats
        [HttpGet("me/stats")]
        public async Task<ActionResult<UserStatsResponseDto>> GetMyStats()
        {
            var stats = await _userStatsService.GetStatsForUserAsync();
            return Ok(stats);
        }
    }
}