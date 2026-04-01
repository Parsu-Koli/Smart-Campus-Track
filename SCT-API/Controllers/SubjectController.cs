using Microsoft.AspNetCore.Mvc;
using SCT_BLL.DTOs.Subject;
using SCT_BLL.Interfaces;
namespace SCT_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        private readonly ISubjectService _subjectService;

        public SubjectController(ISubjectService subjectService)
        {
            _subjectService = subjectService ?? throw new ArgumentNullException(nameof(subjectService));
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SubjectReadDTO>>> GetAllSubjects()
        {
            var subjects = await _subjectService.GetAllSubjectsAsync();
            return Ok(subjects);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SubjectReadDTO>> GetSubjectById(int id)
        {
            var subject = await _subjectService.GetSubjectByIdAsync(id);
            if (subject == null)
                return NotFound($"Subject with Id {id} not found");

            return Ok(subject);
        }

        [HttpPost]
        public async Task<ActionResult<SubjectReadDTO>> CreateSubject([FromBody] SubjectCreateDTO dto)
        {
            if (dto == null)
                return BadRequest("Subject data is required");

            var created = await _subjectService.CreateSubjectAsync(dto);

            return CreatedAtAction(nameof(GetSubjectById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSubject(int id, [FromBody] SubjectUpdateDTO dto)
        {
            if (dto == null || id != dto.Id)
                return BadRequest("Invalid subject data");

            await _subjectService.UpdateSubjectAsync(dto);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSubject(int id)
        {
            await _subjectService.DeleteSubjectAsync(id);
            return NoContent();
        }
    }
}