using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIVELS_ERP.Data;
using SIVELS_ERP.Models.Masters;
using SIVELS_ERP.Models.Masters.Dtos;

namespace SIVELS_ERP.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DistrictController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DistrictController> _logger;

        public DistrictController(ApplicationDbContext context, ILogger<DistrictController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/District
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DistrictMasterDto>>> GetAllDistricts()
        {
            var districtList = await _context.DistrictMasters
                .AsNoTracking()
                .Select(d => new DistrictMasterDto
                {
                    DistrictId = d.DistrictId,
                    StateId = d.StateId,
                    DistrictCode = d.DistrictCode ?? string.Empty,
                    DistrictName = d.DistrictName ?? string.Empty,
                    IsActive = d.IsActive,
                    CreatedBy = d.CreatedBy,
                    CreatedAt = d.CreatedAt,
                    ModifiedBy = d.ModifiedBy,
                    ModifiedAt = d.ModifiedAt
                })
                .ToListAsync();

            return Ok(districtList);
        }

        // GET: api/District/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<DistrictMasterDto>> GetDistrictById(int id)
        {
            var district = await _context.DistrictMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.DistrictId == id);

            if (district == null)
            {
                return NotFound(new { Message = $"District with Id {id} not found." });
            }

            var districtDto = new DistrictMasterDto
            {
                DistrictId = district.DistrictId,
                StateId = district.StateId,
                DistrictCode = district.DistrictCode ?? string.Empty,
                DistrictName = district.DistrictName ?? string.Empty,
                IsActive = district.IsActive,
                CreatedBy = district.CreatedBy,
                CreatedAt = district.CreatedAt,
                ModifiedBy = district.ModifiedBy,
                ModifiedAt = district.ModifiedAt
            };

            return Ok(districtDto);
        }

        // POST: api/District
        [HttpPost]
        public async Task<ActionResult<DistrictMasterDto>> CreateDistrict([FromBody] DistrictMasterDto districtDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var isDuplicateCode = await _context.DistrictMasters
                .AsNoTracking()
                .AnyAsync(d => d.DistrictCode == districtDto.DistrictCode && d.StateId == districtDto.StateId);

            if (isDuplicateCode)
            {
                return Conflict(new { Message = $"DistrictCode '{districtDto.DistrictCode}' already exists for this state." });
            }

            var newDistrict = new DistrictMaster
            {
                StateId = districtDto.StateId,
                DistrictCode = districtDto.DistrictCode.Trim(),
                DistrictName = districtDto.DistrictName.Trim(),
                IsActive = districtDto.IsActive,
                CreatedBy = districtDto.CreatedBy,
                CreatedAt = DateTime.UtcNow,
                ModifiedBy = null,
                ModifiedAt = null
            };

            _context.DistrictMasters.Add(newDistrict);
            await _context.SaveChangesAsync();

            districtDto.DistrictId = newDistrict.DistrictId;
            districtDto.CreatedAt = newDistrict.CreatedAt;

            return CreatedAtAction(nameof(GetDistrictById), new { id = newDistrict.DistrictId }, districtDto);
        }

        // PUT: api/District/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateDistrict(int id, [FromBody] DistrictMasterDto districtDto)
        {
            if (id != districtDto.DistrictId)
            {
                return BadRequest(new { Message = "DistrictId in the URL does not match the payload." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingDistrict = await _context.DistrictMasters.FirstOrDefaultAsync(d => d.DistrictId == id);

            if (existingDistrict == null)
            {
                return NotFound(new { Message = $"District with Id {id} not found." });
            }

            var isDuplicateCode = await _context.DistrictMasters
                .AsNoTracking()
                .AnyAsync(d => d.DistrictCode == districtDto.DistrictCode
                               && d.StateId == districtDto.StateId
                               && d.DistrictId != id);

            if (isDuplicateCode)
            {
                return Conflict(new { Message = $"DistrictCode '{districtDto.DistrictCode}' already exists for this state." });
            }

            existingDistrict.StateId = districtDto.StateId;
            existingDistrict.DistrictCode = districtDto.DistrictCode.Trim();
            existingDistrict.DistrictName = districtDto.DistrictName.Trim();
            existingDistrict.IsActive = districtDto.IsActive;
            existingDistrict.ModifiedBy = districtDto.ModifiedBy;
            existingDistrict.ModifiedAt = DateTime.UtcNow;
            // CreatedBy / CreatedAt intentionally not overwritten on update

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/District/5 (hard delete)
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteDistrict(int id)
        {
            var district = await _context.DistrictMasters.FirstOrDefaultAsync(d => d.DistrictId == id);

            if (district == null)
            {
                return NotFound(new { Message = $"District with Id {id} not found." });
            }

            _context.DistrictMasters.Remove(district);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}