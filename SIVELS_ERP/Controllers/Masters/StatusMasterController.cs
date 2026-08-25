using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models.Masters;

namespace SIVELS_ERP.Controllers.Masters
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatusMasterController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StatusMasterController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/StatusMaster
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StatusMasterDto>>> GetAll()
        {
            var statuses = await _context.StatusMasters
                .OrderBy(s => s.DisplayOrder ?? int.MaxValue)
                .ThenBy(s => s.StatusName)
                .Select(s => MapToDto(s))
                .ToListAsync();

            return Ok(statuses);
        }

        // GET: api/StatusMaster/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<StatusMasterDto>> GetById(int id)
        {
            var status = await _context.StatusMasters.FindAsync(id);

            if (status == null)
            {
                return NotFound(new { message = $"Status with Id {id} not found." });
            }

            return Ok(MapToDto(status));
        }

        // POST: api/StatusMaster
        [HttpPost]
        public async Task<ActionResult<StatusMasterDto>> Create([FromBody] StatusMasterDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var codeExists = await _context.StatusMasters
                .AnyAsync(s => s.StatusCode.ToLower() == dto.StatusCode.Trim().ToLower());

            if (codeExists)
            {
                return Conflict(new { message = "A status with this code already exists." });
            }

            var entity = new StatusMaster
            {
                StatusCode = dto.StatusCode.Trim(),
                StatusName = dto.StatusName.Trim(),
                IsActive = dto.IsActive,
                DisplayOrder = dto.DisplayOrder,
                CreatedBy = dto.CreatedBy,
                CreatedDate = DateTime.Now
            };

            _context.StatusMasters.Add(entity);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = entity.StatusId }, MapToDto(entity));
        }

        // PUT: api/StatusMaster/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] StatusMasterDto dto)
        {
            if (id != dto.StatusId)
            {
                return BadRequest(new { message = "Id in URL does not match Id in request body." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var entity = await _context.StatusMasters.FindAsync(id);

            if (entity == null)
            {
                return NotFound(new { message = $"Status with Id {id} not found." });
            }

            var codeExists = await _context.StatusMasters
                .AnyAsync(s => s.StatusId != id &&
                               s.StatusCode.ToLower() == dto.StatusCode.Trim().ToLower());

            if (codeExists)
            {
                return Conflict(new { message = "A status with this code already exists." });
            }

            entity.StatusCode = dto.StatusCode.Trim();
            entity.StatusName = dto.StatusName.Trim();
            entity.IsActive = dto.IsActive;
            entity.DisplayOrder = dto.DisplayOrder;
            entity.ModifiedBy = dto.ModifiedBy;
            entity.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(MapToDto(entity));
        }

        // DELETE: api/StatusMaster/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.StatusMasters.FindAsync(id);

            if (entity == null)
            {
                return NotFound(new { message = $"Status with Id {id} not found." });
            }

            _context.StatusMasters.Remove(entity);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Status deleted successfully." });
        }

        private static StatusMasterDto MapToDto(StatusMaster entity)
        {
            return new StatusMasterDto
            {
                StatusId = entity.StatusId,
                StatusCode = entity.StatusCode,
                StatusName = entity.StatusName,
                IsActive = entity.IsActive,
                DisplayOrder = entity.DisplayOrder,
                CreatedBy = entity.CreatedBy,
                CreatedDate = entity.CreatedDate,
                ModifiedBy = entity.ModifiedBy,
                ModifiedDate = entity.ModifiedDate
            };
        }
    }
}