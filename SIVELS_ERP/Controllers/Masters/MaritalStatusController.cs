using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models.Masters;
using SIVELS_ERP.Models.Masters.Dtos;

namespace SIVELS_ERP.Controllers
{
    [ApiController]
    [Route("api/marital-status")]
    public class MaritalStatusController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<MaritalStatusController> _logger;

        public MaritalStatusController(ApplicationDbContext context, ILogger<MaritalStatusController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/marital-status
        // Returns ALL records (active + inactive). Frontend decides how to display status.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MaritalStatusMasterDto>>> GetAllMaritalStatuses()
        {
            var list = await _context.MaritalStatusMasters
                .AsNoTracking()
                .Select(m => new MaritalStatusMasterDto
                {
                    MaritalStatusId = m.MaritalStatusId,
                    MaritalStatusCode = m.MaritalStatusCode ?? string.Empty,
                    MaritalStatusName = m.MaritalStatusName ?? string.Empty,
                    IsActive = m.IsActive,
                    CreatedBy = m.CreatedBy,
                    CreatedAt = m.CreatedAt,
                    ModifiedBy = m.ModifiedBy,
                    ModifiedAt = m.ModifiedAt
                })
                .ToListAsync();

            return Ok(list);
        }

        // GET: api/marital-status/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<MaritalStatusMasterDto>> GetMaritalStatusById(int id)
        {
            var status = await _context.MaritalStatusMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.MaritalStatusId == id);

            if (status == null)
            {
                return NotFound(new { Message = $"MaritalStatus with Id {id} not found." });
            }

            var dto = new MaritalStatusMasterDto
            {
                MaritalStatusId = status.MaritalStatusId,
                MaritalStatusCode = status.MaritalStatusCode ?? string.Empty,
                MaritalStatusName = status.MaritalStatusName ?? string.Empty,
                IsActive = status.IsActive,
                CreatedBy = status.CreatedBy,
                CreatedAt = status.CreatedAt,
                ModifiedBy = status.ModifiedBy,
                ModifiedAt = status.ModifiedAt
            };

            return Ok(dto);
        }

        // POST: api/marital-status
        [HttpPost]
        public async Task<ActionResult<MaritalStatusMasterDto>> CreateMaritalStatus([FromBody] MaritalStatusMasterDto statusDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var isDuplicateCode = await _context.MaritalStatusMasters
                .AsNoTracking()
                .AnyAsync(m => m.MaritalStatusCode == statusDto.MaritalStatusCode);

            if (isDuplicateCode)
            {
                return Conflict(new { Message = $"MaritalStatusCode '{statusDto.MaritalStatusCode}' already exists." });
            }

            var isDuplicateName = await _context.MaritalStatusMasters
                .AsNoTracking()
                .AnyAsync(m => m.MaritalStatusName == statusDto.MaritalStatusName);

            if (isDuplicateName)
            {
                return Conflict(new { Message = $"MaritalStatusName '{statusDto.MaritalStatusName}' already exists." });
            }

            var newStatus = new MaritalStatusMaster
            {
                MaritalStatusCode = statusDto.MaritalStatusCode.Trim(),
                MaritalStatusName = statusDto.MaritalStatusName.Trim(),
                IsActive = statusDto.IsActive,
                CreatedBy = statusDto.CreatedBy,
                CreatedAt = DateTime.UtcNow,
                ModifiedBy = null,
                ModifiedAt = null
            };

            _context.MaritalStatusMasters.Add(newStatus);
            await _context.SaveChangesAsync();

            statusDto.MaritalStatusId = newStatus.MaritalStatusId;
            statusDto.CreatedAt = newStatus.CreatedAt;

            return CreatedAtAction(nameof(GetMaritalStatusById), new { id = newStatus.MaritalStatusId }, statusDto);
        }

        // PUT: api/marital-status/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateMaritalStatus(int id, [FromBody] MaritalStatusMasterDto statusDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingStatus = await _context.MaritalStatusMasters.FirstOrDefaultAsync(m => m.MaritalStatusId == id);

            if (existingStatus == null)
            {
                return NotFound(new { Message = $"MaritalStatus with Id {id} not found." });
            }

            var isDuplicateCode = await _context.MaritalStatusMasters
                .AsNoTracking()
                .AnyAsync(m => m.MaritalStatusCode == statusDto.MaritalStatusCode && m.MaritalStatusId != id);

            if (isDuplicateCode)
            {
                return Conflict(new { Message = $"MaritalStatusCode '{statusDto.MaritalStatusCode}' already exists." });
            }

            var isDuplicateName = await _context.MaritalStatusMasters
                .AsNoTracking()
                .AnyAsync(m => m.MaritalStatusName == statusDto.MaritalStatusName && m.MaritalStatusId != id);

            if (isDuplicateName)
            {
                return Conflict(new { Message = $"MaritalStatusName '{statusDto.MaritalStatusName}' already exists." });
            }

            existingStatus.MaritalStatusCode = statusDto.MaritalStatusCode.Trim();
            existingStatus.MaritalStatusName = statusDto.MaritalStatusName.Trim();
            existingStatus.IsActive = statusDto.IsActive;
            existingStatus.ModifiedBy = statusDto.ModifiedBy;
            existingStatus.ModifiedAt = DateTime.UtcNow;
            // CreatedBy / CreatedAt intentionally not overwritten on update

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/marital-status/5 (soft delete)
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteMaritalStatus(int id)
        {
            var status = await _context.MaritalStatusMasters.FirstOrDefaultAsync(m => m.MaritalStatusId == id);

            if (status == null)
            {
                return NotFound(new { Message = $"MaritalStatus with Id {id} not found." });
            }

            status.IsActive = false;
            status.ModifiedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { Message = $"MaritalStatus with Id {id} has been deactivated." });
        }
    }
}