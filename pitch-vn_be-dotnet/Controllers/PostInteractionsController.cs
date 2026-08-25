using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using pitch_vn_be_dotnet.Services.PostInteractionService;
using pitch_vn_be_dotnet.DTOs.PostInteraction;

namespace pitch_vn_be_dotnet.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class PostInteractionsController : ControllerBase
    {
        private readonly IPostInteractionService _service;

        public PostInteractionsController(IPostInteractionService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var entity = await _service.GetByIdAsync(id);
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePostInteractionDto dto)
        {
            var entity = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePostInteractionDto dto)
        {
            var entity = await _service.UpdateAsync(id, dto);
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
