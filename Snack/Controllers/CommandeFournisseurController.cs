using Microsoft.AspNetCore.Mvc;
using Snack.DTO;
using Snack.Services;

namespace Snack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommandeFournisseurController : ControllerBase
    {
        private readonly ICommandeFournisseurService _service;

        public CommandeFournisseurController(ICommandeFournisseurService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return result != null ? Ok(result) : NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CommandeFournisseurDTO dto)
        {
            var created = await _service.AddAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.IdCommandeFournisseur }, created);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] CommandeFournisseurDTO dto)
        {
            var success = await _service.UpdateAsync(dto);
            return success ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);
            return success ? NoContent() : NotFound();
        }
    }
}
