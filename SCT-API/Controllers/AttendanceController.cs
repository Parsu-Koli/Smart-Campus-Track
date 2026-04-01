using Microsoft.AspNetCore.Mvc;
using SCT_BLL.DTOs.StudentAttendance;
using SCT_BLL.Interfaces;

namespace SCT_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _attendanceService;

        public AttendanceController(IAttendanceService attendanceService)
        {
            _attendanceService = attendanceService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _attendanceService.GetAllAttendance();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var data = await _attendanceService.GetAttendanceById(id);
                return Ok(data);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AttendanceCreateDTO dto)
        {
            var result = await _attendanceService.CreateAttendance(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] AttendanceUpdateDTO dto)
        {
            if (id != dto.Id)
                return BadRequest("ID mismatch");

            var result = await _attendanceService.UpdateAttendance(dto);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _attendanceService.DeleteAttendance(id);
            return NoContent();
        }

        [HttpGet("student/{studentId}")]
        public async Task<IActionResult> GetByStudent(int studentId)
        {
            try
            {
                var data = await _attendanceService.GetByStudentId(studentId);
                return Ok(data);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("class/{classId}")]
        public async Task<IActionResult> GetByClass(int classId)
        {
            var data = await _attendanceService.GetByClassId(classId);
            return Ok(data);
        }

        [HttpGet("date/{date}")]
        public async Task<IActionResult> GetByDate(DateTime date)
        {
            var data = await _attendanceService.GetByDate(date);
            return Ok(data);
        }
    }
}