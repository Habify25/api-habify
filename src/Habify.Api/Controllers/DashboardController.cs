using Microsoft.AspNetCore.Mvc;
using Habify.Api.Services.Interfaces;
using Habify.Api.Dtos.Dashboards;
using Microsoft.AspNetCore.Authorization;


namespace Habify.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/v1/dashboard")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        // GET /api/v1/dashboard/today
        [HttpGet("today")]
        public async Task<ActionResult<TodayDashboardResponseDto>> GetToday()
        {
            var result = await _dashboardService.GetTodayAsync();
            return Ok(result);
        }

        // GET /api/v1/dashboard/summary
        [HttpGet("summary")]
        public async Task<ActionResult<DashboardSummaryDto>> GetSummary()
        {
            var result = await _dashboardService.GetSummaryAsync();
            return Ok(result);
        }
    }
}