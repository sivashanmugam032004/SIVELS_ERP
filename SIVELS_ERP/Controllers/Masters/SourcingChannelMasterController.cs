using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models.Masters;

namespace SIVELS_ERP.Controllers.Masters
{
    [Route("api/[controller]")]
    [ApiController]
    public class SourcingChannelMasterController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SourcingChannelMasterController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/SourcingChannelMaster
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SourcingChannelMasterDto>>> GetAll()
        {
            var channels = await _context.SourcingChannelMasters
                .OrderBy(s => s.SourcingChannelName)
                .Select(s => MapToDto(s))
                .ToListAsync();

            return Ok(channels);
        }

        // GET: api/SourcingChannelMaster/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<SourcingChannelMasterDto>> GetById(int id)
        {
            var channel = await _context.SourcingChannelMasters.FindAsync(id);

            if (channel == null)
            {
                return NotFound(new { message = $"Sourcing channel with Id {id} not found." });
            }

            return Ok(MapToDto(channel));
        }

        // POST: api/SourcingChannelMaster
        [HttpPost]
        public async Task<ActionResult<SourcingChannelMasterDto>> Create([FromBody] SourcingChannelMasterDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var codeExists = await _context.SourcingChannelMasters
                .AnyAsync(s => s.SourcingChannelCode.ToLower() == dto.SourcingChannelCode.Trim().ToLower());

            if (codeExists)
            {
                return Conflict(new { message = "A sourcing channel with this code already exists." });
            }

            var entity = new SourcingChannelMaster
            {
                SourcingChannelCode = dto.SourcingChannelCode.Trim(),
                SourcingChannelName = dto.SourcingChannelName.Trim(),
                IsActive = dto.IsActive,
                CreatedBy = dto.CreatedBy,
                CreatedAt = DateTime.Now
            };

            _context.SourcingChannelMasters.Add(entity);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = entity.SourcingChannelId }, MapToDto(entity));
        }

        // PUT: api/SourcingChannelMaster/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] SourcingChannelMasterDto dto)
        {
            if (id != dto.SourcingChannelId)
            {
                return BadRequest(new { message = "Id in URL does not match Id in request body." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var entity = await _context.SourcingChannelMasters.FindAsync(id);

            if (entity == null)
            {
                return NotFound(new { message = $"Sourcing channel with Id {id} not found." });
            }

            var codeExists = await _context.SourcingChannelMasters
                .AnyAsync(s => s.SourcingChannelId != id &&
                               s.SourcingChannelCode.ToLower() == dto.SourcingChannelCode.Trim().ToLower());

            if (codeExists)
            {
                return Conflict(new { message = "A sourcing channel with this code already exists." });
            }

            entity.SourcingChannelCode = dto.SourcingChannelCode.Trim();
            entity.SourcingChannelName = dto.SourcingChannelName.Trim();
            entity.IsActive = dto.IsActive;
            entity.ModifiedBy = dto.ModifiedBy;
            entity.ModifiedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(MapToDto(entity));
        }

        // DELETE: api/SourcingChannelMaster/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.SourcingChannelMasters.FindAsync(id);

            if (entity == null)
            {
                return NotFound(new { message = $"Sourcing channel with Id {id} not found." });
            }

            _context.SourcingChannelMasters.Remove(entity);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Sourcing channel deleted successfully." });
        }

        private static SourcingChannelMasterDto MapToDto(SourcingChannelMaster entity)
        {
            return new SourcingChannelMasterDto
            {
                SourcingChannelId = entity.SourcingChannelId,
                SourcingChannelCode = entity.SourcingChannelCode,
                SourcingChannelName = entity.SourcingChannelName,
                IsActive = entity.IsActive,
                CreatedBy = entity.CreatedBy,
                CreatedAt = entity.CreatedAt,
                ModifiedBy = entity.ModifiedBy,
                ModifiedAt = entity.ModifiedAt
            };
        }
    }
}