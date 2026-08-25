using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models.Masters;

namespace SIVELS_ERP.Controllers.Masters
{
    [Route("api/[controller]")]
    [ApiController]
    public class InterestTypeMasterController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public InterestTypeMasterController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/InterestTypeMaster
        [HttpGet]
        public async Task<ActionResult<IEnumerable<InterestTypeMasterDto>>> GetAll()
        {
            var interestTypes = await _context.InterestTypeMasters
                .OrderBy(i => i.InterestTypeName)
                .Select(i => MapToDto(i))
                .ToListAsync();

            return Ok(interestTypes);
        }

        // GET: api/InterestTypeMaster/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<InterestTypeMasterDto>> GetById(int id)
        {
            var interestType = await _context.InterestTypeMasters.FindAsync(id);

            if (interestType == null)
            {
                return NotFound(new { message = $"Interest type with Id {id} not found." });
            }

            return Ok(MapToDto(interestType));
        }

        // POST: api/InterestTypeMaster
        [HttpPost]
        public async Task<ActionResult<InterestTypeMasterDto>> Create([FromBody] InterestTypeMasterDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nameExists = await _context.InterestTypeMasters
                .AnyAsync(i => i.InterestTypeName.ToLower() == dto.InterestTypeName.Trim().ToLower());

            if (nameExists)
            {
                return Conflict(new { message = "An interest type with this name already exists." });
            }

            var entity = new InterestTypeMaster
            {
                InterestTypeName = dto.InterestTypeName.Trim(),
                InterestTypeCode = string.IsNullOrWhiteSpace(dto.InterestTypeCode) ? null : dto.InterestTypeCode.Trim(),
                CreatedBy = dto.CreatedBy,
                CreatedDate = DateTime.Now,
                IsActive = dto.IsActive
            };

            _context.InterestTypeMasters.Add(entity);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = entity.InterestTypeId }, MapToDto(entity));
        }

        // PUT: api/InterestTypeMaster/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] InterestTypeMasterDto dto)
        {
            if (id != dto.InterestTypeId)
            {
                return BadRequest(new { message = "Id in URL does not match Id in request body." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var entity = await _context.InterestTypeMasters.FindAsync(id);

            if (entity == null)
            {
                return NotFound(new { message = $"Interest type with Id {id} not found." });
            }

            var nameExists = await _context.InterestTypeMasters
                .AnyAsync(i => i.InterestTypeId != id &&
                               i.InterestTypeName.ToLower() == dto.InterestTypeName.Trim().ToLower());

            if (nameExists)
            {
                return Conflict(new { message = "An interest type with this name already exists." });
            }

            entity.InterestTypeName = dto.InterestTypeName.Trim();
            entity.InterestTypeCode = string.IsNullOrWhiteSpace(dto.InterestTypeCode) ? null : dto.InterestTypeCode.Trim();
            entity.IsActive = dto.IsActive;
            entity.ModifiedBy = dto.ModifiedBy;
            entity.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(MapToDto(entity));
        }

        // DELETE: api/InterestTypeMaster/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.InterestTypeMasters.FindAsync(id);

            if (entity == null)
            {
                return NotFound(new { message = $"Interest type with Id {id} not found." });
            }

            _context.InterestTypeMasters.Remove(entity);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Interest type deleted successfully." });
        }

        private static InterestTypeMasterDto MapToDto(InterestTypeMaster entity)
        {
            return new InterestTypeMasterDto
            {
                InterestTypeId = entity.InterestTypeId,
                InterestTypeName = entity.InterestTypeName,
                InterestTypeCode = entity.InterestTypeCode,
                CreatedBy = entity.CreatedBy,
                CreatedDate = entity.CreatedDate,
                ModifiedBy = entity.ModifiedBy,
                ModifiedDate = entity.ModifiedDate,
                IsActive = entity.IsActive
            };
        }
    }
}