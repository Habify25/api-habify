using Microsoft.AspNetCore.Mvc;
using Habify.Api.Services.Interfaces;
using Habify.Api.Dtos.DailyCheckins;
using Habify.Api.Dtos.Habits;

namespace Habify.Api.Controllers
{
    [ApiController]
    [Route("api/v1/habits/{habitId:int}/checkins")]
    public class CheckinsController : ControllerBase
    {
        private readonly ICheckinService _checkinService;

        public CheckinsController(ICheckinService checkinService)
        {
            _checkinService = checkinService;
        }



        // POST: api/v1/habits/{habitId}/checkins
        // body: { "date": "2026-01-08", "notes": "...", "completed": true }
        [HttpPost]
        public async Task<ActionResult<DailyCheckinResponseDto>> UpsertCheckin(int habitId,
            [FromBody] DailyCheckinCreateDto dto)
        {
            var result = await _checkinService.UpsertAsync(habitId, dto);
            //if exists, update; else create,  the logic of upsert is in the service layer

            if (result == null)
                return NotFound(); // habit not found / not owned, because we check for ownership in service

            return Ok(result); // 200 OK 
        }


        // GET: api/v1/habits/{habitId}/checkins?from=2026-01-01&to=2026-01-31
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DailyCheckinResponseDto>>> GetCheckins(
            int habitId,
            [FromQuery] DateOnly? from,
            [FromQuery] DateOnly? to)
        {
            var result = await _checkinService.GetInRangeAsync(habitId, from, to);

            if (result == null)
                return NotFound(); // habit not found / not owned

            return Ok(result);
        }


        // GET: api/v1/habits/{habitId}/checkins/stats
        [HttpGet("stats")]
        public async Task<ActionResult<HabitStatsDto>> GetStats(int habitId)
        {
            var stats = await _checkinService.GetHabitStatsAsync(habitId);
            if (stats == null) return NotFound();
            return Ok(stats);
        }
        

        // PATCH: api/v1/habits/{habitId}/checkins/{checkinId}
        // body: { "completed": true, "notes": "..." }
        [HttpPatch("{checkinId:int}")]
        public async Task<ActionResult<DailyCheckinResponseDto>> UpdateCheckin(
            int habitId,
            int checkinId,
            [FromBody] DailyCheckinUpdateDto dto)
        {
            var updated = await _checkinService.UpdateAsync(habitId, checkinId, dto);

            if (updated == null)
                return NotFound();

            return Ok(updated);
        }

        // DELETE: api/v1/habits/{habitId}/checkins/{checkinId}
        [HttpDelete("{checkinId:int}")]
        public async Task<IActionResult> DeleteCheckin(int habitId, int checkinId)
        {
            var deleted = await _checkinService.DeleteAsync(habitId, checkinId);

            if (!deleted)
                return NotFound();

            return NoContent();
        }



        //POST /api/habits/{habitId}/checkins/{checkinId}/photo 
        // multipart/form-data: file=<image>
        [HttpPost("{checkinId:int}/photo")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<DailyCheckinResponseDto>> UploadPhoto(
            int habitId,
            int checkinId,
            [FromForm] IFormFile file)
        {
            var result = await _checkinService.UploadPhotoAsync(habitId, checkinId, file);

            if (result == null)
                return NotFound(); // or BadRequest() depending on how you want to handle invalid file

            return Ok(result); // returns updated checkin with PhotoPath filled
        }

        //DELETE /api/habits/{habitId}/checkins/{checkinId}/photo
        [HttpDelete("{checkinId:int}/photo")]
        public async Task<ActionResult<DailyCheckinResponseDto>> DeletePhoto(
            int habitId,
            int checkinId)
        {
            var result = await _checkinService.DeletePhotoAsync(habitId, checkinId);

            if (result == null)
                return NotFound();

            return Ok(result); // returns updated checkin with PhotoPath = null
        }
    }
}
