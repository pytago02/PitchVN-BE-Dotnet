using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using pitch_vn_be_dotnet.DTOs.MasterData;
using pitch_vn_be_dotnet.Models.MasterData;
using pitch_vn_be_dotnet.Services.MasterDataService;

namespace pitch_vn_be_dotnet.Controllers.MasterData
{
    [ApiController]
    public abstract class BaseMasterDataController<TEntity> : ControllerBase where TEntity : BaseMasterData
    {
        protected readonly IMasterDataService<TEntity> _service;

        protected BaseMasterDataController(IMasterDataService<TEntity> service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize]
        public virtual async Task<ActionResult<IEnumerable<TEntity>>> GetAll([FromQuery] bool includeInactive = false)
        {
            var items = await _service.GetAllAsync(includeInactive);
            return Ok(items);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<TEntity>> GetById(Guid id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        [Authorize(Roles = "admin")]
        public async Task<ActionResult<TEntity>> Create([FromBody] MasterDataDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "admin")]
        public async Task<ActionResult<TEntity>> Update(Guid id, [FromBody] MasterDataDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var updated = await _service.UpdateAsync(id, dto);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
