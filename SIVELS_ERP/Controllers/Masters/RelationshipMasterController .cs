using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models.Masters;

namespace SIVELS_ERP.Controllers.Masters
{
    [Route("api/[controller]")]
    [ApiController]
    public class RelationshipMasterController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RelationshipMasterController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/RelationshipMaster
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RelationshipMasterDto>>> GetAll()
        {
            var relationships = await _context.RelationshipMasters
                .OrderBy(r => r.RelationshipName)
                .Select(r => MapToDto(r))
                .ToListAsync();

            return Ok(relationships);
        }

        // GET: api/RelationshipMaster/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<RelationshipMasterDto>> GetById(int id)
        {
            var relationship = await _context.RelationshipMasters.FindAsync(id);

            if (relationship == null)
            {
                return NotFound(new { message = $"Relationship with Id {id} not found." });
            }

            return Ok(MapToDto(relationship));
        }

        // POST: api/RelationshipMaster
        [HttpPost]
        public async Task<ActionResult<RelationshipMasterDto>> Create([FromBody] RelationshipMasterDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var codeExists = await _context.RelationshipMasters
                .AnyAsync(r => r.RelationshipCode.ToLower() == dto.RelationshipCode.Trim().ToLower());

            if (codeExists)
            {
                return Conflict(new { message = "A relationship with this code already exists." });
            }

            var entity = new RelationshipMaster
            {
                RelationshipCode = dto.RelationshipCode.Trim(),
                RelationshipName = dto.RelationshipName.Trim(),
                IsActive = dto.IsActive,
                CreatedBy = dto.CreatedBy,
                CreatedAt = DateTime.Now
            };

            _context.RelationshipMasters.Add(entity);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = entity.RelationshipId }, MapToDto(entity));
        }

        // PUT: api/RelationshipMaster/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] RelationshipMasterDto dto)
        {
            if (id != dto.RelationshipId)
            {
                return BadRequest(new { message = "Id in URL does not match Id in request body." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var entity = await _context.RelationshipMasters.FindAsync(id);

            if (entity == null)
            {
                return NotFound(new { message = $"Relationship with Id {id} not found." });
            }

            var codeExists = await _context.RelationshipMasters
                .AnyAsync(r => r.RelationshipId != id &&
                               r.RelationshipCode.ToLower() == dto.RelationshipCode.Trim().ToLower());

            if (codeExists)
            {
                return Conflict(new { message = "A relationship with this code already exists." });
            }

            entity.RelationshipCode = dto.RelationshipCode.Trim();
            entity.RelationshipName = dto.RelationshipName.Trim();
            entity.IsActive = dto.IsActive;
            entity.ModifiedBy = dto.ModifiedBy;
            entity.ModifiedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(MapToDto(entity));
        }

        // DELETE: api/RelationshipMaster/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.RelationshipMasters.FindAsync(id);

            if (entity == null)
            {
                return NotFound(new { message = $"Relationship with Id {id} not found." });
            }

            _context.RelationshipMasters.Remove(entity);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Relationship deleted successfully." });
        }

        private static RelationshipMasterDto MapToDto(RelationshipMaster entity)
        {
            return new RelationshipMasterDto
            {
                RelationshipId = entity.RelationshipId,
                RelationshipCode = entity.RelationshipCode,
                RelationshipName = entity.RelationshipName,
                IsActive = entity.IsActive,
                CreatedBy = entity.CreatedBy,
                CreatedAt = entity.CreatedAt,
                ModifiedBy = entity.ModifiedBy,
                ModifiedAt = entity.ModifiedAt
            };
        }
    }
}