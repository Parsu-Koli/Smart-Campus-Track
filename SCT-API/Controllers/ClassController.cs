using Microsoft.AspNetCore.Mvc;
using SCT_BLL.DTOs.Class;
using SCT_BLL.Interfaces;

namespace SCT_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassController : ControllerBase
    {
        private readonly IClassService _service;

        public ClassController(IClassService service)
        {
            _service = service;
        }

        // ✅ GET ALL
        [HttpGet]
        public IActionResult GetClasses()
        {
            try
            {
                var result = _service.GetClasses();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // ✅ GET BY ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var result = _service.GetByID(id);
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

        // ✅ CREATE
        [HttpPost]
        public IActionResult CreateClass([FromBody] ClassCreateDTO dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                _service.CreateClass(dto);

                return Ok(new
                {
                    message = "Class Created Successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // ✅ UPDATE
        [HttpPut("{id}")]
        public IActionResult UpdateClass(int id, [FromBody] ClassUpdateDTO dto)
        {
            try
            {
                if (id != dto.Id)
                    return BadRequest("ID mismatch");

                _service.UpdateClass(dto);

                return Ok(new
                {
                    message = "Class Updated Successfully"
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

        // ✅ DELETE
        [HttpDelete("{id}")]
        public IActionResult DeleteClass(int id)
        {
            try
            {
                _service.DeleteClass(id);

                return Ok(new
                {
                    message = "Class Deleted Successfully"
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