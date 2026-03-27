using Microsoft.AspNetCore.Mvc;
using SCT_BLL.DTOs.HOD;
using SCT_BLL.Interfaces;


namespace SCT_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HodController : ControllerBase
    {
        private readonly IHodService _service;

        public HodController(IHodService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _service.GetAllAsync();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var data = await _service.GetByIdAsync(id);
            if (data == null) return NotFound();
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateHodDto dto)
        {
            await _service.CreateAsync(dto);
            return Ok("HOD Created Successfully");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateHodDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return Ok("HOD Updated Successfully");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok("HOD Deleted Successfully");
        }
    }
}