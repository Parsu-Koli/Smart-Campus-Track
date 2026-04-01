using Microsoft.AspNetCore.Mvc;
using SCT_BLL.DTOs.TeacherAttendance;
using SCT_BLL.Interfaces;

namespace SCT_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeacherAttendanceController : ControllerBase
    {
        private readonly ITeacherAttendanceService _service;

        public TeacherAttendanceController(ITeacherAttendanceService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAll());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try { return Ok(await _service.GetById(id)); }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TeacherAttendanceCreateDTO dto)
        {
            var created = await _service.Create(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] TeacherAttendanceUpdateDTO dto)
        {
            if (id != dto.Id) return BadRequest("ID mismatch");
            var updated = await _service.Update(dto);
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.Delete(id);
            return NoContent();
        }

        [HttpGet("teacher/{teacherId}")]
        public async Task<IActionResult> GetByTeacher(int teacherId)
        {
            try { return Ok(await _service.GetByTeacherId(teacherId)); }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
        }

        [HttpGet("class/{classId}")]
        public async Task<IActionResult> GetByClass(int classId)
        {
            try { return Ok(await _service.GetByClassId(classId)); }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
        }

        [HttpGet("date/{date}")]
        public async Task<IActionResult> GetByDate(DateTime date)
        {
            try { return Ok(await _service.GetByDate(date)); }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
        }
    }
}