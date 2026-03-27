using Microsoft.AspNetCore.Mvc;
using SCT_BLL.DTOs.Course;
using SCT_BLL.Interfaces;

namespace SCT_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController(ICourseService service) : ControllerBase
    {
        private readonly ICourseService _service = service;

        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                var result = _service.GetAll();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                var result = _service.GetCourseDetail(id);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        public IActionResult AddCourse([FromBody] CourseCreateDTO course)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                _service.Add(course);

                return Ok(new
                {
                    message = "Course Added Successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateCourse(int id, [FromBody] CourseUpdateDTO course)
        {
            try
            {
                if (id != course.Id)
                    return BadRequest("ID mismatch");

                _service.Update(course);

                return Ok(new
                {
                    message = "Course Updated Successfully"
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteCourse(int id)
        {
            try
            {
                _service.Delete(id);

                return Ok(new
                {
                    message = "Course Deleted Successfully"
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}