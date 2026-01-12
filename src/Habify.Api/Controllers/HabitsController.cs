using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Habify.Api.Dtos.Habits;
using Habify.Api.Services.Interfaces;


namespace Habify.Api.Controllers
{
    [ApiController]
    [Route("api/v1/habits")] 
    //its important to version your api, so v1 stands for version 1
    //with versioning, you can make changes to your api in the future without breaking existing clients
    public class HabitsController : ControllerBase
    {
        private readonly IHabitService _habitService; 
        private readonly ICheckinService _checkinService;
        // Constructor: DI injects HabitService
        public HabitsController(IHabitService habitService, ICheckinService checkinService)
        {
            _habitService = habitService;
            _checkinService = checkinService;
        }


        // GET: api/v1/habits
        [HttpGet]
        public async Task<ActionResult<IEnumerable<HabitResponseDto>>> GetHabits()
        {
            var habits = await _habitService.GetAllAsync(); //this might change based on the layers
            return Ok(habits); // 200 OK
        }

        //should we add filtering here? or it isnts needed
        //// GET: api/v1/habits?active=true&search=water&category=fitness
        // [HttpGet]
        // public async Task<ActionResult<IEnumerable<HabitResponseDto>>> GetHabits(
        //     [FromQuery] bool? active,
        //     [FromQuery] string? search,
        //     [FromQuery] string? category
        // )
        // {
        //     var habits = await _habitService.GetAllAsync(active, search, category);
        //     return Ok(habits);
        // }

        // GET: api/v1/habits/{id}
        //ex. api/v1/habits/123
        [HttpGet("{id:int}")]
        public async Task<ActionResult<HabitResponseDto>> GetHabit(int id)
        {
            var habit = await _habitService.GetByIdAsync(id);

            if (habit == null)
                return NotFound(); // 404

            return Ok(habit); // 200 OK
        }

        // POST: api/v1/habits
        //we take in a HabitCreateDto from the request body, and returno a dto, and create a new habit in the db
        [HttpPost]
        public async Task<ActionResult<HabitResponseDto>> CreateHabit(
            [FromBody] HabitCreateDto dto)
        {
            var created = await _habitService.CreateAsync(dto);

            // 201 Created + Location header
            return CreatedAtAction(
                nameof(GetHabit),
                new { id = created.HabitId },
                created
            );
        }

        // PUT: api/v1/habits/{id}
        //this is for updating, we might do patch, so we dont have to send all data, just the fields we want to update
        //[HttpPatch("{id:int}")] --> consult on this later, for now we do put
        [HttpPut("{id:int}")]
        public async Task<ActionResult<HabitResponseDto>> UpdateHabit(
            int id,
            [FromBody] HabitUpdateDto dto)
        {
            var updated = await _habitService.UpdateAsync(id, dto);

            if (updated == null)
                return NotFound(); // 404

            return Ok(updated); // 200 OK
        }

        // PATCH: api/v1/habits/{id}/pause
        [HttpPatch("{id:int}/pause")]
        public async Task<ActionResult<HabitResponseDto>> PauseHabit(int id)
        {
            var dto = new HabitUpdateDto { IsActive = false };
            var updated = await _habitService.UpdateAsync(id, dto);
            if (updated == null) 
                return NotFound();

            return Ok(updated);
        }

        // PATCH: api/v1/habits/{id}/resume
        [HttpPatch("{id:int}/resume")]
        public async Task<ActionResult<HabitResponseDto>> ResumeHabit(int id)
        {
            var dto = new HabitUpdateDto { IsActive = true };
            var updated = await _habitService.UpdateAsync(id, dto);
            if (updated == null) return NotFound();
            return Ok(updated);
        }


        // DELETE: api/v1/habits/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteHabit(int id)
        {
            var deleted = await _habitService.DeleteAsync(id);

            if (!deleted)
                return NotFound(); // 404

            return NoContent(); // 204
        }


        //GET /api/v1/habits/{id}/stats
        [HttpGet("{id:int}/stats")]
        public async Task<ActionResult<HabitStatsDto>> GetStats(int id)
        {
            var stats = await _checkinService.GetHabitStatsAsync(id);
            if (stats == null) return NotFound();
            return Ok(stats);
        }
    }
}
