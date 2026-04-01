using Microsoft.AspNetCore.Mvc;
using SCT_BLL.DTOs.Schedule;
using SCT_BLL.Interfaces;

namespace SCT_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ScheduleController : ControllerBase
    {
        private readonly IScheduleService _scheduleService;

        public ScheduleController(IScheduleService scheduleService)
        {
            _scheduleService = scheduleService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _scheduleService.GetAllSchedules();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var data = await _scheduleService.GetScheduleById(id);
                return Ok(data);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ScheduleCreateDTO dto)
        {
            var result = await _scheduleService.CreateSchedule(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ScheduleUpdateDTO dto)
        {
            if (id != dto.Id)
                return BadRequest("ID mismatch");

            var result = await _scheduleService.UpdateSchedule(dto);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _scheduleService.DeleteSchedule(id);
            return NoContent();
        }
    }
}