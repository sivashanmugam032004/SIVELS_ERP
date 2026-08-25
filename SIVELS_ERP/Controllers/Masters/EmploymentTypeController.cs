using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models.Masters;
using SIVELS_ERP.Models.Masters.Dtos;

namespace SIVELS_ERP.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmploymentTypeController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<EmploymentTypeController> _logger;

        public EmploymentTypeController(ApplicationDbContext context, ILogger<EmploymentTypeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/EmploymentType
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmploymentTypeDto>>> GetAllEmploymentTypes()
        {
            var employmentTypeList = await _context.EmploymentTypes
                .AsNoTracking()
                .Select(e => new EmploymentTypeDto
                {
                    EmploymentTypeId = e.EmploymentTypeId,
                    EmploymentCode = e.EmploymentCode ?? string.Empty,
                    EmploymentTypeName = e.EmploymentTypeName ?? string.Empty,
                    IsActive = e.IsActive,
                    CreatedBy = e.CreatedBy,
                    CreatedAt = e.CreatedAt,
                    ModifiedBy = e.ModifiedBy,
                    ModifiedAt = e.ModifiedAt
                })
                .ToListAsync();

            return Ok(employmentTypeList);
        }

        // GET: api/EmploymentType/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<EmploymentTypeDto>> GetEmploymentTypeById(int id)
        {
            var employmentType = await _context.EmploymentTypes
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.EmploymentTypeId == id);

            if (employmentType == null)
            {
                return NotFound(new { Message = $"EmploymentType with Id {id} not found." });
            }

            var employmentTypeDto = new EmploymentTypeDto
            {
                EmploymentTypeId = employmentType.EmploymentTypeId,
                EmploymentCode = employmentType.EmploymentCode ?? string.Empty,
                EmploymentTypeName = employmentType.EmploymentTypeName ?? string.Empty,
                IsActive = employmentType.IsActive,
                CreatedBy = employmentType.CreatedBy,
                CreatedAt = employmentType.CreatedAt,
                ModifiedBy = employmentType.ModifiedBy,
                ModifiedAt = employmentType.ModifiedAt
            };

            return Ok(employmentTypeDto);
        }

        // POST: api/EmploymentType
        [HttpPost]
        public async Task<ActionResult<EmploymentTypeDto>> CreateEmploymentType([FromBody] EmploymentTypeDto employmentTypeDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var isDuplicateCode = await _context.EmploymentTypes
                .AsNoTracking()
                .AnyAsync(e => e.EmploymentCode == employmentTypeDto.EmploymentCode);

            if (isDuplicateCode)
            {
                return Conflict(new { Message = $"EmploymentCode '{employmentTypeDto.EmploymentCode}' already exists." });
            }

            var newEmploymentType = new EmploymentTypeMaster
            {
                EmploymentCode = employmentTypeDto.EmploymentCode.Trim(),
                EmploymentTypeName = employmentTypeDto.EmploymentTypeName.Trim(),
                IsActive = employmentTypeDto.IsActive,
                CreatedBy = employmentTypeDto.CreatedBy,
                CreatedAt = employmentTypeDto.CreatedAt ?? DateTime.UtcNow,
                ModifiedBy = null,
                ModifiedAt = null
            };

            _context.EmploymentTypes.Add(newEmploymentType);
            await _context.SaveChangesAsync();

            employmentTypeDto.EmploymentTypeId = newEmploymentType.EmploymentTypeId;
            employmentTypeDto.CreatedAt = newEmploymentType.CreatedAt;

            return CreatedAtAction(nameof(GetEmploymentTypeById), new { id = newEmploymentType.EmploymentTypeId }, employmentTypeDto);
        }

        // PUT: api/EmploymentType/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateEmploymentType(int id, [FromBody] EmploymentTypeDto employmentTypeDto)
        {
            if (id != employmentTypeDto.EmploymentTypeId)
            {
                return BadRequest(new { Message = "EmploymentTypeId in the URL does not match the payload." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingEmploymentType = await _context.EmploymentTypes.FirstOrDefaultAsync(e => e.EmploymentTypeId == id);

            if (existingEmploymentType == null)
            {
                return NotFound(new { Message = $"EmploymentType with Id {id} not found." });
            }

            var isDuplicateCode = await _context.EmploymentTypes
                .AsNoTracking()
                .AnyAsync(e => e.EmploymentCode == employmentTypeDto.EmploymentCode && e.EmploymentTypeId != id);

            if (isDuplicateCode)
            {
                return Conflict(new { Message = $"EmploymentCode '{employmentTypeDto.EmploymentCode}' already exists." });
            }

            existingEmploymentType.EmploymentCode = employmentTypeDto.EmploymentCode.Trim();
            existingEmploymentType.EmploymentTypeName = employmentTypeDto.EmploymentTypeName.Trim();
            existingEmploymentType.IsActive = employmentTypeDto.IsActive;
            existingEmploymentType.ModifiedBy = employmentTypeDto.ModifiedBy;
            existingEmploymentType.ModifiedAt = DateTime.UtcNow;
            // CreatedBy / CreatedAt intentionally not overwritten on update

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var stillExists = await _context.EmploymentTypes.AnyAsync(e => e.EmploymentTypeId == id);
                if (!stillExists)
                {
                    return NotFound(new { Message = $"EmploymentType with Id {id} not found." });
                }
                throw;
            }

            return NoContent();
        }

        // DELETE: api/EmploymentType/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteEmploymentType(int id)
        {
            var employmentType = await _context.EmploymentTypes.FirstOrDefaultAsync(e => e.EmploymentTypeId == id);

            if (employmentType == null)
            {
                return NotFound(new { Message = $"EmploymentType with Id {id} not found." });
            }

            _context.EmploymentTypes.Remove(employmentType);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}